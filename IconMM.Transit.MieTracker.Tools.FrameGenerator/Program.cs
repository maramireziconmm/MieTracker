using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using IconMM.Transit.MieTracker.Tools.FrameGenerator.Entities;
using IconMM.Transit.MieTracker.Tools.FrameGenerator.Enum;
using Microsoft.Extensions.Configuration;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using Spectre.Console;

namespace IconMM.Transit.MieTracker.Tools.FrameGenerator;

public class Program
{
    private static int _secuenciaGlobal;
    private static IConfiguration? _configuration;

    // Configuraciones cargadas
    private static string _mongoUrl = string.Empty;
    private static string _databaseName = string.Empty;
    private static string _collectionName = string.Empty;
    private static string _statisticsCollectionName = "frameGenerator_frame_statistics"; // Nueva colección
    private static string _templatesCollectionName = "frameGenerator_frame_templates"; // Nueva colección
    private static string _clientName = string.Empty;
    private static string _mieId = string.Empty;
    private static string _emisor = string.Empty;
    private static string _receptor = string.Empty;

    // Cliente MongoDB singleton
    private static IMongoClient? _mongoClient;
    private static IMongoDatabase? _mongoDatabase;

    public static async Task Main(string[] args)
    {
        try
        {
            Console.OutputEncoding = Encoding.UTF8;

            ConfigurarSerializadoresMongoDB();
            CargarConfiguracion();
            InicializarClienteMongoDB();

            while (true)
            {
                AnsiConsole.Clear();

                AnsiConsole.Write(
                    new FigletText("Trama Generator")
                        .Centered()
                        .Color(Color.Cyan1));

                AnsiConsole.MarkupLine("[dim]Generador de tramas para sistema ferroviario[/]\n");

                MostrarConfiguracionActual();

                try
                {
                    var opcion = AnsiConsole.Prompt(
                        new SelectionPrompt<string>()
                            .Title("[yellow]¿Qué deseas hacer?[/]")
                            .PageSize(12)
                            .AddChoices(
                                "📝 Generar nueva trama",
                                "📋 Usar plantilla guardada",
                                "💾 Guardar plantilla nueva",
                                "🗑️  Eliminar plantilla",
                                "⚙️  Cambiar configuración",
                                "📊 Ver estadísticas",
                                "📈 Ver estadísticas por tipo",
                                "🔌 Test conexión MongoDB",
                                "❌ Salir"));

                    switch (opcion)
                    {
                        case "📝 Generar nueva trama":
                            await GenerarYGuardarTrama();
                            break;
                        case "📋 Usar plantilla guardada":
                            await UsarPlantilla();
                            break;
                        case "💾 Guardar plantilla nueva":
                            await GuardarNuevaPlantilla();
                            break;
                        case "🗑️  Eliminar plantilla":
                            await EliminarPlantilla();
                            break;
                        case "⚙️  Cambiar configuración":
                            CambiarConfiguracion();
                            break;
                        case "📊 Ver estadísticas":
                            await MostrarEstadisticas();
                            break;
                        case "📈 Ver estadísticas por tipo":
                            await MostrarEstadisticasPorTipo();
                            break;
                        case "🔌 Test conexión MongoDB":
                            await TestConexionMongoDB();
                            AnsiConsole.MarkupLine("\n[dim]Presiona cualquier tecla para continuar...[/]");
                            Console.ReadKey();
                            break;
                        case "❌ Salir":
                            AnsiConsole.MarkupLine("\n[cyan]¡Hasta pronto![/]");
                            return;
                    }
                }
                catch (Exception ex)
                {
                    MostrarError("Error en la operación", ex);
                    Console.ReadKey();
                }
            }
        }
        catch (Exception ex)
        {
            MostrarError("Error fatal al iniciar la aplicación", ex);
            Console.ReadKey();
        }
    }

    private static void ConfigurarSerializadoresMongoDB()
    {
        try
        {
            BsonSerializer.RegisterSerializer(typeof(DateTime), new DateTimeSerializer(DateTimeKind.Local));

            var pack = new ConventionPack
            {
                new IgnoreExtraElementsConvention(true),
                new IgnoreIfNullConvention(true),
                new EnumRepresentationConvention(BsonType.String) // Enums como string
            };

            ConventionRegistry.Register("CustomConventions", pack, t => true);
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[yellow]⚠ Advertencia al configurar serializadores: {ex.Message}[/]");
        }
    }

    private static void InicializarClienteMongoDB()
    {
        try
        {
            AnsiConsole.Status()
                .Spinner(Spinner.Known.Dots)
                .SpinnerStyle(new Style(Color.Cyan1))
                .Start("[yellow]Inicializando cliente MongoDB...[/]", ctx =>
                {
                    var url = new MongoUrl(_mongoUrl);
                    var settings = MongoClientSettings.FromUrl(url);

                    settings.ServerSelectionTimeout = TimeSpan.FromSeconds(30);
                    settings.ConnectTimeout = TimeSpan.FromSeconds(5);
                    settings.SocketTimeout = Timeout.InfiniteTimeSpan;
                    settings.HeartbeatInterval = TimeSpan.FromSeconds(10);
                    settings.RetryWrites = true;

                    _mongoClient = new MongoClient(settings);
                    _mongoDatabase = _mongoClient.GetDatabase(_databaseName);

                    ctx.Status("[green]✓[/] Cliente MongoDB inicializado");
                });
        }
        catch (Exception ex)
        {
            MostrarError("Error al inicializar cliente MongoDB", ex);
            throw;
        }
    }

    private static async Task<bool> TestConexionMongoDB()
    {
        try
        {
            var conexionExitosa = false;

            await AnsiConsole.Status()
                .Spinner(Spinner.Known.Dots)
                .SpinnerStyle(new Style(Color.Cyan1))
                .StartAsync("[yellow]Probando conexión a MongoDB...[/]", async ctx =>
                {
                    try
                    {
                        if (_mongoClient == null || _mongoDatabase == null)
                            throw new Exception("Cliente MongoDB no inicializado");

                        ctx.Status("[yellow]Ejecutando ping...[/]");

                        var pingCommand = new BsonDocument("ping", 1);
                        var adminDb = _mongoClient.GetDatabase("admin");
                        await adminDb.RunCommandAsync<BsonDocument>(pingCommand);

                        ctx.Status("[yellow]Listando bases de datos...[/]");
                        var databases = await _mongoClient.ListDatabaseNamesAsync();
                        var dbList = await databases.ToListAsync();

                        ctx.Status("[green]✓[/] Conexión exitosa");
                        conexionExitosa = true;

                        AnsiConsole.MarkupLine("\n[green]✓[/] Conexión a MongoDB exitosa");
                        AnsiConsole.MarkupLine($"[dim]Bases de datos encontradas: {dbList.Count}[/]");
                        AnsiConsole.MarkupLine($"[dim]Base de datos actual: {_databaseName}[/]");
                    }
                    catch (Exception ex)
                    {
                        AnsiConsole.MarkupLine($"\n[red]✗[/] Error de conexión: {ex.Message}");
                        conexionExitosa = false;
                    }
                });

            return conexionExitosa;
        }
        catch (Exception ex)
        {
            MostrarError("Error al probar conexión", ex);
            return false;
        }
    }

    private static void CargarConfiguracion()
    {
        try
        {
            AnsiConsole.Status()
                .Spinner(Spinner.Known.Dots)
                .SpinnerStyle(new Style(Color.Cyan1))
                .Start("[yellow]Cargando configuración...[/]", ctx =>
                {
                    var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                    var currentDirectory = Directory.GetCurrentDirectory();
                    var executablePath = Assembly.GetExecutingAssembly().Location;
                    var executableDirectory = Path.GetDirectoryName(executablePath) ?? baseDirectory;

                    ctx.Status("[yellow]Buscando appsettings.json...[/]");

                    var searchPaths = new List<(string Description, string Path)>
                    {
                        ("Current Directory", Path.Combine(currentDirectory, "appsettings.json")),
                        ("Base Directory", Path.Combine(baseDirectory, "appsettings.json")),
                        ("Executable Directory", Path.Combine(executableDirectory, "appsettings.json")),
                        ("Parent of Base",
                            Path.Combine(Directory.GetParent(baseDirectory)?.FullName ?? baseDirectory,
                                "appsettings.json"))
                    };

                    string? foundConfigPath = null;
                    string? foundDescription = null;

                    foreach (var (description, path) in searchPaths)
                    {
                        ctx.Status($"[dim]Verificando: {description}[/]");

                        if (File.Exists(path))
                        {
                            foundConfigPath = path;
                            foundDescription = description;
                            ctx.Status($"[green]✓ Encontrado en: {description}[/]");
                            break;
                        }
                    }

                    var builder = new ConfigurationBuilder()
                        .SetBasePath(baseDirectory);

                    if (foundConfigPath != null)
                    {
                        builder.AddJsonFile(foundConfigPath, false, true);
                        ctx.Status($"[green]Cargando desde: {foundDescription}[/]");
                    }
                    else
                    {
                        ctx.Status("[yellow]⚠ No se encontró appsettings.json[/]");
                        builder.AddJsonFile("appsettings.json", true, true);
                    }

                    _configuration = builder.Build();

                    _mongoUrl = _configuration["MongoDB:ConnectionString"]
                                ??
                                "mongodb://root:Iconmm2k8@192.168.60.159:27017,192.168.60.159:27018,192.168.60.159:27019";
                    _databaseName = _configuration["MongoDB:DatabaseName"] ?? "mie-tracking";
                    _collectionName = _configuration["MongoDB:CollectionName"] ?? "Processed_frames";
                    _statisticsCollectionName =
                        _configuration["MongoDB:StatisticsCollectionName"] ?? "frame_statistics";
                    _templatesCollectionName = _configuration["MongoDB:TemplatesCollectionName"] ?? "frame_templates";
                    _clientName = _configuration["DefaultValues:ClientName"] ?? "SEE1";
                    _mieId = _configuration["DefaultValues:MieId"] ?? "MIE1";
                    _emisor = _configuration["DefaultValues:Emisor"] ?? "MIE1";
                    _receptor = _configuration["DefaultValues:Receptor"] ?? "SEE1";

                    ctx.Status("[green]✓[/] Configuración cargada exitosamente");
                });
        }
        catch (Exception ex)
        {
            MostrarError("Error al cargar la configuración", ex);
            MostrarInformacionRutas();
            throw;
        }
    }

    private static void MostrarInformacionRutas()
    {
        var infoTable = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Yellow)
            .AddColumn("[yellow]Ruta[/]")
            .AddColumn("[cyan]Valor[/]");

        infoTable.AddRow("Base Directory", AppDomain.CurrentDomain.BaseDirectory);
        infoTable.AddRow("Current Directory", Directory.GetCurrentDirectory());
        infoTable.AddRow("Executable Location", Assembly.GetExecutingAssembly().Location);

        var execDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        if (execDir != null) infoTable.AddRow("Executable Directory", execDir);

        AnsiConsole.Write(infoTable);
    }

    private static void MostrarConfiguracionActual()
    {
        try
        {
            var configTable = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(Color.Blue)
                .AddColumn("[yellow]Configuración[/]")
                .AddColumn("[cyan]Valor[/]");

            configTable.AddRow("Client Name", $"[green]{_clientName}[/]");
            configTable.AddRow("MIE ID", $"[green]{_mieId}[/]");
            configTable.AddRow("Emisor", $"[green]{_emisor}[/]");
            configTable.AddRow("Receptor", $"[green]{_receptor}[/]");
            configTable.AddRow("Base de Datos", $"[dim]{_databaseName}[/]");
            configTable.AddRow("Secuencia Actual", $"[cyan]{_secuenciaGlobal}[/]");

            AnsiConsole.Write(configTable);
            AnsiConsole.WriteLine();
        }
        catch (Exception ex)
        {
            MostrarError("Error al mostrar configuración", ex);
        }
    }

    private static void CambiarConfiguracion()
    {
        try
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[yellow]⚙️  Cambiar Configuración[/]\n");

            _clientName = AnsiConsole.Ask("[yellow]Client Name:[/]", _clientName);
            _mieId = AnsiConsole.Ask("[yellow]MIE ID:[/]", _mieId);
            _emisor = AnsiConsole.Ask("[yellow]Emisor:[/]", _emisor);
            _receptor = AnsiConsole.Ask("[yellow]Receptor:[/]", _receptor);

            var resetearSecuencia = AnsiConsole.Confirm("[yellow]¿Resetear secuencia a 0?[/]", false);
            if (resetearSecuencia) _secuenciaGlobal = 0;

            AnsiConsole.MarkupLine("\n[green]✓[/] Configuración actualizada");
            AnsiConsole.MarkupLine("[dim]Presiona cualquier tecla para continuar...[/]");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            MostrarError("Error al cambiar configuración", ex);
            Console.ReadKey();
        }
    }

    private static async Task MostrarEstadisticas()
    {
        try
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[yellow]📊 Estadísticas Generales[/]\n");

            if (_mongoDatabase == null)
            {
                AnsiConsole.MarkupLine("[red]Base de datos no inicializada[/]");
                AnsiConsole.MarkupLine("[dim]Presiona cualquier tecla para continuar...[/]");
                Console.ReadKey();
                return;
            }

            await AnsiConsole.Status()
                .Spinner(Spinner.Known.Dots)
                .SpinnerStyle(new Style(Color.Cyan1))
                .StartAsync("[yellow]Cargando estadísticas...[/]", async ctx =>
                {
                    var collection = _mongoDatabase.GetCollection<AppStatistics>(_statisticsCollectionName);

                    var totalTramas = await collection.CountDocumentsAsync(FilterDefinition<AppStatistics>.Empty);
                    var ultimaTrama = await collection.Find(FilterDefinition<AppStatistics>.Empty)
                        .SortByDescending(s => s.CreatedAt)
                        .Limit(1)
                        .FirstOrDefaultAsync();

                    var statsTable = new Table()
                        .Border(TableBorder.Heavy)
                        .BorderColor(Color.Green)
                        .AddColumn("[yellow]Métrica[/]")
                        .AddColumn("[cyan]Valor[/]");

                    statsTable.AddRow("Total tramas generadas (sesión)", $"[green]{_secuenciaGlobal}[/]");
                    statsTable.AddRow("Total tramas en BD", $"[green]{totalTramas}[/]");
                    statsTable.AddRow("Cliente actual", $"[cyan]{_clientName}[/]");
                    statsTable.AddRow("MIE actual", $"[cyan]{_mieId}[/]");

                    if (ultimaTrama != null)
                    {
                        statsTable.AddRow("Última trama", ultimaTrama.CreatedAt.ToString("dd/MM/yyyy HH:mm:ss"));
                        statsTable.AddRow("Último tipo", $"[yellow]{ultimaTrama.TipoMensaje}[/]");
                    }

                    AnsiConsole.Write(statsTable);
                });

            AnsiConsole.MarkupLine("\n[dim]Presiona cualquier tecla para continuar...[/]");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            MostrarError("Error al mostrar estadísticas", ex);
            Console.ReadKey();
        }
    }

    private static async Task MostrarEstadisticasPorTipo()
    {
        try
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[yellow]📈 Estadísticas por Tipo de Mensaje[/]\n");

            if (_mongoDatabase == null)
            {
                AnsiConsole.MarkupLine("[red]Base de datos no inicializada[/]");
                AnsiConsole.MarkupLine("[dim]Presiona cualquier tecla para continuar...[/]");
                Console.ReadKey();
                return;
            }

            await AnsiConsole.Status()
                .Spinner(Spinner.Known.Dots)
                .SpinnerStyle(new Style(Color.Cyan1))
                .StartAsync("[yellow]Analizando tipos de mensaje...[/]", async ctx =>
                {
                    var collection = _mongoDatabase.GetCollection<AppStatistics>(_statisticsCollectionName);

                    var pipeline = new[]
                    {
                        new BsonDocument("$group", new BsonDocument
                        {
                            { "_id", "$tipo_mensaje" },
                            { "count", new BsonDocument("$sum", 1) }
                        }),
                        new BsonDocument("$sort", new BsonDocument("count", -1))
                    };

                    var results = await collection.Aggregate<BsonDocument>(pipeline).ToListAsync();

                    var typeTable = new Table()
                        .Border(TableBorder.Rounded)
                        .BorderColor(Color.Cyan1)
                        .AddColumn("[yellow]Tipo de Mensaje[/]")
                        .AddColumn("[yellow]Código[/]")
                        .AddColumn("[cyan]Cantidad[/]");

                    foreach (var result in results)
                    {
                        var tipoMensaje = (TipoMensaje)result["_id"].AsInt32;
                        var count = result["count"].AsInt32;
                        var codigo = (int)tipoMensaje;

                        var color = tipoMensaje switch
                        {
                            TipoMensaje.AltaCTC => "green",
                            TipoMensaje.BajaCTC => "red",
                            TipoMensaje.Ocupacion => "yellow",
                            TipoMensaje.Liberacion => "blue",
                            TipoMensaje.Proyeccion => "cyan",
                            _ => "white"
                        };

                        typeTable.AddRow(
                            $"[{color}]{tipoMensaje}[/]",
                            $"[dim]{codigo}[/]",
                            $"[{color}]{count}[/]");
                    }

                    AnsiConsole.Write(typeTable);
                });

            AnsiConsole.MarkupLine("\n[dim]Presiona cualquier tecla para continuar...[/]");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            MostrarError("Error al mostrar estadísticas por tipo", ex);
            Console.ReadKey();
        }
    }

    private static async Task GenerarYGuardarTrama()
    {
        try
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[yellow]📝 Generar Nueva Trama[/]\n");

            // 1. SELECCIONAR TIPO DE MENSAJE
            var tipoMensaje = SeleccionarTipoMensaje();

            // 2. SOLICITAR DATOS
            var numeroTren = AnsiConsole.Prompt(
                new TextPrompt<string>("[yellow]Número del tren[/] [dim](máx 5 chars)[/]:")
                    .PromptStyle("green")
                    .ValidationErrorMessage("[red]El número debe tener máximo 5 caracteres[/]")
                    .Validate(input =>
                    {
                        if (string.IsNullOrWhiteSpace(input))
                            return ValidationResult.Error("[red]El número de tren no puede estar vacío[/]");
                        if (input.Length > 5)
                            return ValidationResult.Error("[red]Máximo 5 caracteres[/]");
                        return ValidationResult.Success();
                    }));

            var estacion = AnsiConsole.Prompt(
                new TextPrompt<string>("[yellow]Estación[/] [dim](máx 3 chars)[/]:")
                    .PromptStyle("green")
                    .ValidationErrorMessage("[red]La estación debe tener máximo 3 caracteres[/]")
                    .Validate(input =>
                    {
                        if (string.IsNullOrWhiteSpace(input))
                            return ValidationResult.Error("[red]La estación no puede estar vacía[/]");
                        if (input.Length > 3)
                            return ValidationResult.Error("[red]Máximo 3 caracteres[/]");
                        return ValidationResult.Success();
                    }));

            var objeto = AnsiConsole.Prompt(
                new TextPrompt<string>("[yellow]Objeto[/] [dim](máx 6 chars)[/]:")
                    .PromptStyle("green")
                    .ValidationErrorMessage("[red]El objeto debe tener máximo 6 caracteres[/]")
                    .Validate(input =>
                    {
                        if (string.IsNullOrWhiteSpace(input))
                            return ValidationResult.Error("[red]El objeto no puede estar vacío[/]");
                        if (input.Length > 6)
                            return ValidationResult.Error("[red]Máximo 6 caracteres[/]");
                        return ValidationResult.Success();
                    }));

            var direccion = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[yellow]Dirección:[/]")
                    .AddChoices("1 - Izquierda → Derecha", "0 - Derecha → Izquierda"));

            var direccionChar = direccion[0];

            var secuenciaActual = Interlocked.Increment(ref _secuenciaGlobal);

            // 3. GENERAR TRAMA
            var base64Frame = string.Empty;

            try
            {
                await AnsiConsole.Status()
                    .Spinner(Spinner.Known.Dots)
                    .SpinnerStyle(new Style(Color.Green))
                    .StartAsync("[yellow]Generando trama...[/]", async ctx =>
                    {
                        await Task.Run(() =>
                        {
                            base64Frame = CrearMensaje4Base64(
                                _emisor,
                                _receptor,
                                numeroTren,
                                estacion,
                                objeto,
                                direccionChar,
                                (ushort)secuenciaActual,
                                tipoMensaje); // NUEVO PARÁMETRO
                        });
                        ctx.Status("[green]✓[/] Trama generada");
                    });
            }
            catch (Exception ex)
            {
                MostrarError("Error al generar la trama", ex);
                Interlocked.Decrement(ref _secuenciaGlobal);
                Console.ReadKey();
                return;
            }

            // 4. MOSTRAR TRAMA
            MostrarDetallesTrama(tipoMensaje, base64Frame, numeroTren, estacion, objeto, direccionChar,
                secuenciaActual);

            var hash = GenerarHash(base64Frame);

            // 5. CONFIRMAR GUARDADO
            var confirmar = AnsiConsole.Confirm("\n[yellow]¿Guardar en MongoDB?[/]");

            if (confirmar)
            {
                var guardadoExitoso = await GuardarEnMongoDB(base64Frame, hash, _clientName, _mieId);
                if (guardadoExitoso)
                {
                    // Guardar estadísticas
                    await GuardarEstadisticas(tipoMensaje, numeroTren, estacion, objeto, direccionChar.ToString(),
                        secuenciaActual, hash);
                }
                else
                {
                    Interlocked.Decrement(ref _secuenciaGlobal);
                    Console.ReadKey();
                    return;
                }
            }
            else
            {
                AnsiConsole.MarkupLine("[yellow]Operación cancelada[/]");
                Interlocked.Decrement(ref _secuenciaGlobal);
            }

            // 6. CONTINUAR EN MODO RÁPIDO
            var continuar = AnsiConsole.Confirm("\n[yellow]¿Generar otra trama con estos datos?[/]", false);
            if (continuar)
            {
                await GenerarYGuardarTramaRapida(tipoMensaje, numeroTren, estacion, objeto, direccionChar);
            }
            else
            {
                AnsiConsole.MarkupLine("\n[dim]Presiona cualquier tecla para volver al menú...[/]");
                Console.ReadKey();
            }
        }
        catch (Exception ex)
        {
            MostrarError("Error general al generar y guardar trama", ex);
            Console.ReadKey();
        }
    }

    private static TipoMensaje SeleccionarTipoMensaje()
    {
        var seleccion = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[yellow]🎯 Seleccione el tipo de mensaje:[/]")
                .PageSize(10)
                .AddChoices(
                    "1 - Alta CTC",
                    "2 - Baja CTC",
                    "4 - Ocupación",
                    "5 - Liberación",
                    "6 - Proyección"));

        return seleccion[0] switch
        {
            '1' => TipoMensaje.AltaCTC,
            '2' => TipoMensaje.BajaCTC,
            '4' => TipoMensaje.Ocupacion,
            '5' => TipoMensaje.Liberacion,
            '6' => TipoMensaje.Proyeccion,
            _ => TipoMensaje.Ocupacion
        };
    }

    private static void MostrarDetallesTrama(TipoMensaje tipoMensaje, string base64Frame, string numeroTren,
        string estacion, string objeto, char direccion, int secuencia)
    {
        var color = tipoMensaje switch
        {
            TipoMensaje.AltaCTC => Color.Green,
            TipoMensaje.BajaCTC => Color.Red,
            TipoMensaje.Ocupacion => Color.Yellow,
            TipoMensaje.Liberacion => Color.Blue,
            TipoMensaje.Proyeccion => Color.Cyan1,
            _ => Color.White
        };

        var panel = new Panel($"[cyan]{base64Frame}[/]")
            .Header($"[{color.ToMarkup()}]Trama Base64 - {tipoMensaje} (Código {(int)tipoMensaje})[/]")
            .BorderColor(color);
        AnsiConsole.Write(panel);

        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Grey)
            .AddColumn(new TableColumn("[yellow]Campo[/]").Centered())
            .AddColumn(new TableColumn("[yellow]Valor[/]"));

        table.AddRow("Tipo Mensaje", $"[{color.ToMarkup()}]{tipoMensaje} ({(int)tipoMensaje})[/]");
        table.AddRow("Número Tren", $"[cyan]{numeroTren.PadLeft(5, '0')}[/]");
        table.AddRow("Estación", $"[cyan]{estacion}[/]");
        table.AddRow("Objeto", $"[cyan]{objeto}[/]");
        table.AddRow("Dirección", $"[cyan]{direccion}[/]");
        table.AddRow("Secuencia", $"[cyan]{secuencia}[/]");

        AnsiConsole.Write(table);
    }

    private static async Task GenerarYGuardarTramaRapida(TipoMensaje tipoMensaje, string numeroTren, string estacion,
        string objeto, char direccion)
    {
        try
        {
            while (true)
            {
                AnsiConsole.Clear();
                AnsiConsole.MarkupLine($"[green]⚡ Modo Rápido - {tipoMensaje}[/]\n");

                var secuenciaActual = Interlocked.Increment(ref _secuenciaGlobal);

                var base64Frame = CrearMensaje4Base64(
                    _emisor,
                    _receptor,
                    numeroTren,
                    estacion,
                    objeto,
                    direccion,
                    (ushort)secuenciaActual,
                    tipoMensaje);

                var hash = GenerarHash(base64Frame);

                AnsiConsole.MarkupLine($"[dim]Trama:[/] [cyan]{base64Frame}[/]");
                AnsiConsole.MarkupLine($"[dim]Secuencia:[/] [yellow]{secuenciaActual}[/]");
                AnsiConsole.MarkupLine($"[dim]Tipo:[/] [yellow]{tipoMensaje} ({(int)tipoMensaje})[/]\n");

                var guardadoExitoso = await GuardarEnMongoDB(base64Frame, hash, _clientName, _mieId);

                if (guardadoExitoso)
                {
                    await GuardarEstadisticas(tipoMensaje, numeroTren, estacion, objeto, direccion.ToString(),
                        secuenciaActual, hash);
                }
                else
                {
                    Interlocked.Decrement(ref _secuenciaGlobal);
                    AnsiConsole.MarkupLine("[red]Error al guardar. Presiona cualquier tecla para continuar...[/]");
                    Console.ReadKey();
                    break;
                }

                var continuar = AnsiConsole.Confirm("\n[yellow]¿Generar otra trama con estos mismos datos?[/]");
                if (!continuar) break;
            }
        }
        catch (Exception ex)
        {
            MostrarError("Error en modo rápido", ex);
            Console.ReadKey();
        }
    }

    private static async Task<bool> GuardarEnMongoDB(string content, string hash, string clientName, string mieId)
    {
        try
        {
            var exitoso = false;
            Exception? capturedException = null;

            await AnsiConsole.Status()
                .Spinner(Spinner.Known.Dots)
                .SpinnerStyle(new Style(Color.Cyan1))
                .StartAsync("[yellow]Guardando en MongoDB...[/]", async ctx =>
                {
                    try
                    {
                        if (_mongoDatabase == null) throw new Exception("Base de datos MongoDB no inicializada");

                        ctx.Status("[yellow]Obteniendo colección...[/]");
                        var collection = _mongoDatabase.GetCollection<BsonDocument>(_collectionName);

                        var documento = new BsonDocument
                        {
                            { "_id", ObjectId.GenerateNewId() },
                            { "client_name", clientName },
                            { "content", content },
                            { "created_at", DateTime.UtcNow },
                            { "hash", hash },
                            { "mie_id", mieId }
                        };

                        ctx.Status("[yellow]Insertando documento...[/]");
                        await collection.InsertOneAsync(documento);

                        ctx.Status("[green]✓[/] Completado");
                        exitoso = true;

                        AnsiConsole.MarkupLine("\n[green]✓[/] Documento insertado exitosamente");
                        AnsiConsole.MarkupLine($"[dim]ID:[/] [cyan]{documento["_id"]}[/]");
                    }
                    catch (Exception ex)
                    {
                        capturedException = ex;
                        exitoso = false;
                    }
                });

            if (capturedException != null)
            {
                MostrarError("Error al guardar en MongoDB", capturedException);
                return false;
            }

            return exitoso;
        }
        catch (Exception ex)
        {
            MostrarError("Error crítico al guardar en MongoDB", ex);
            return false;
        }
    }

    private static async Task<bool> GuardarEstadisticas(TipoMensaje tipoMensaje, string numeroTren, string estacion,
        string objeto, string direccion, int secuencia, string hash)
    {
        try
        {
            if (_mongoDatabase == null) return false;

            var collection = _mongoDatabase.GetCollection<AppStatistics>(_statisticsCollectionName);

            var estadistica = new AppStatistics
            {
                ClientName = _clientName,
                MieId = _mieId,
                TipoMensaje = tipoMensaje,
                NumeroTren = numeroTren,
                Estacion = estacion,
                Objeto = objeto,
                Direccion = direccion,
                Secuencia = secuencia,
                CreatedAt = DateTime.UtcNow,
                Hash = hash
            };

            await collection.InsertOneAsync(estadistica);
            return true;
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[yellow]⚠ Error al guardar estadísticas: {ex.Message}[/]");
            return false;
        }
    }

    // NUEVAS FUNCIONES PARA PLANTILLAS
    private static async Task GuardarNuevaPlantilla()
    {
        try
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[yellow]💾 Guardar Nueva Plantilla[/]\n");

            var nombre = AnsiConsole.Ask<string>("[yellow]Nombre de la plantilla:[/]");
            var descripcion = AnsiConsole.Ask<string>("[yellow]Descripción (opcional):[/]", string.Empty);

            var tipoMensaje = SeleccionarTipoMensaje();

            var numeroTren = AnsiConsole.Prompt(
                new TextPrompt<string>("[yellow]Número del tren[/] [dim](máx 5 chars)[/]:")
                    .PromptStyle("green")
                    .Validate(input =>
                    {
                        if (string.IsNullOrWhiteSpace(input))
                            return ValidationResult.Error("[red]No puede estar vacío[/]");
                        if (input.Length > 5)
                            return ValidationResult.Error("[red]Máximo 5 caracteres[/]");
                        return ValidationResult.Success();
                    }));

            var estacion = AnsiConsole.Prompt(
                new TextPrompt<string>("[yellow]Estación[/] [dim](máx 3 chars)[/]:")
                    .PromptStyle("green")
                    .Validate(input =>
                    {
                        if (string.IsNullOrWhiteSpace(input))
                            return ValidationResult.Error("[red]No puede estar vacío[/]");
                        if (input.Length > 3)
                            return ValidationResult.Error("[red]Máximo 3 caracteres[/]");
                        return ValidationResult.Success();
                    }));

            var objeto = AnsiConsole.Prompt(
                new TextPrompt<string>("[yellow]Objeto[/] [dim](máx 6 chars)[/]:")
                    .PromptStyle("green")
                    .Validate(input =>
                    {
                        if (string.IsNullOrWhiteSpace(input))
                            return ValidationResult.Error("[red]No puede estar vacío[/]");
                        if (input.Length > 6)
                            return ValidationResult.Error("[red]Máximo 6 caracteres[/]");
                        return ValidationResult.Success();
                    }));

            var direccion = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[yellow]Dirección:[/]")
                    .AddChoices("1 - Izquierda → Derecha", "0 - Derecha → Izquierda"));

            if (_mongoDatabase == null)
            {
                AnsiConsole.MarkupLine("[red]Base de datos no inicializada[/]");
                Console.ReadKey();
                return;
            }

            var collection = _mongoDatabase.GetCollection<TramaTemplate>(_templatesCollectionName);

            var plantilla = new TramaTemplate
            {
                Nombre = nombre,
                Descripcion = descripcion,
                TipoMensaje = tipoMensaje,
                NumeroTren = numeroTren,
                Estacion = estacion,
                Objeto = objeto,
                Direccion = direccion[0].ToString(),
                CreatedAt = DateTime.UtcNow,
                UsoCount = 0
            };

            await collection.InsertOneAsync(plantilla);

            AnsiConsole.MarkupLine("\n[green]✓[/] Plantilla guardada exitosamente");
            AnsiConsole.MarkupLine("[dim]Presiona cualquier tecla para continuar...[/]");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            MostrarError("Error al guardar plantilla", ex);
            Console.ReadKey();
        }
    }

    private static async Task UsarPlantilla()
    {
        try
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[yellow]📋 Usar Plantilla Guardada[/]\n");

            if (_mongoDatabase == null)
            {
                AnsiConsole.MarkupLine("[red]Base de datos no inicializada[/]");
                Console.ReadKey();
                return;
            }

            var collection = _mongoDatabase.GetCollection<TramaTemplate>(_templatesCollectionName);
            var plantillas = await collection.Find(FilterDefinition<TramaTemplate>.Empty).ToListAsync();

            if (!plantillas.Any())
            {
                AnsiConsole.MarkupLine("[yellow]No hay plantillas guardadas[/]");
                Console.ReadKey();
                return;
            }

            var selecciones = plantillas
                .Select(p => $"{p.Nombre} - {p.TipoMensaje} (Tren: {p.NumeroTren})")
                .ToList();

            var seleccion = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[yellow]Selecciona una plantilla:[/]")
                    .PageSize(10)
                    .AddChoices(selecciones));

            var index = selecciones.IndexOf(seleccion);
            var plantillaSeleccionada = plantillas[index];

            // Actualizar contador de uso
            var update = Builders<TramaTemplate>.Update
                .Inc(t => t.UsoCount, 1)
                .Set(t => t.LastUsed, DateTime.UtcNow);
            await collection.UpdateOneAsync(t => t.Id == plantillaSeleccionada.Id, update);

            // Generar trama con la plantilla
            await GenerarYGuardarTramaRapida(
                plantillaSeleccionada.TipoMensaje,
                plantillaSeleccionada.NumeroTren,
                plantillaSeleccionada.Estacion,
                plantillaSeleccionada.Objeto,
                plantillaSeleccionada.Direccion[0]);
        }
        catch (Exception ex)
        {
            MostrarError("Error al usar plantilla", ex);
            Console.ReadKey();
        }
    }

    private static async Task EliminarPlantilla()
    {
        try
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[yellow]🗑️  Eliminar Plantilla[/]\n");

            if (_mongoDatabase == null)
            {
                AnsiConsole.MarkupLine("[red]Base de datos no inicializada[/]");
                Console.ReadKey();
                return;
            }

            var collection = _mongoDatabase.GetCollection<TramaTemplate>(_templatesCollectionName);
            var plantillas = await collection.Find(FilterDefinition<TramaTemplate>.Empty).ToListAsync();

            if (!plantillas.Any())
            {
                AnsiConsole.MarkupLine("[yellow]No hay plantillas guardadas[/]");
                Console.ReadKey();
                return;
            }

            var selecciones = plantillas
                .Select(p => $"{p.Nombre} - {p.TipoMensaje} (Usado {p.UsoCount} veces)")
                .ToList();

            var seleccion = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[yellow]Selecciona una plantilla para eliminar:[/]")
                    .PageSize(10)
                    .AddChoices(selecciones));

            var confirmar = AnsiConsole.Confirm("[red]¿Estás seguro de eliminar esta plantilla?[/]");

            if (confirmar)
            {
                var index = selecciones.IndexOf(seleccion);
                var plantillaSeleccionada = plantillas[index];

                await collection.DeleteOneAsync(t => t.Id == plantillaSeleccionada.Id);

                AnsiConsole.MarkupLine("\n[green]✓[/] Plantilla eliminada exitosamente");
            }
            else
            {
                AnsiConsole.MarkupLine("\n[yellow]Operación cancelada[/]");
            }

            Console.ReadKey();
        }
        catch (Exception ex)
        {
            MostrarError("Error al eliminar plantilla", ex);
            Console.ReadKey();
        }
    }

    private static string CrearMensaje4Base64(string emisor, string receptor, string numeroTren,
        string estacion, string objeto, char direccion, ushort secuencia, TipoMensaje tipoMensaje)
    {
        try
        {
            var mie = Fix(emisor, 4, false);
            var see = Fix(receptor, 4, false);
            var fecha = DateTime.Now.ToString("yyyyMMddHHmmss");

            var seqLSB = (byte)(secuencia & 0xFF);
            var seqMSB = (byte)((secuencia >> 8) & 0xFF);
            var tn = Fix(numeroTren, 5, true, '0');
            var stn = Fix(estacion, 3, false);
            var obj = Fix(objeto, 6, false);
            var dir = direccion == '1' ? (byte)'1' : (byte)'0';

            // El tipo de mensaje se incluye como byte
            var tipoMensajeByte = (byte)(int)tipoMensaje;

            const int payloadLen = 40; // Incrementado en 1 para incluir tipo de mensaje
            var frame = new byte[2 + payloadLen];

            frame[0] = payloadLen;
            frame[1] = tipoMensajeByte; // MODIFICADO: Ahora usa el tipo de mensaje
            var i = 2;

            Encoding.ASCII.GetBytes(mie, 0, 4, frame, i);
            i += 4;
            Encoding.ASCII.GetBytes(see, 0, 4, frame, i);
            i += 4;
            Encoding.ASCII.GetBytes(fecha, 0, 14, frame, i);
            i += 14;
            frame[i++] = seqLSB;
            frame[i++] = seqMSB;
            Encoding.ASCII.GetBytes(tn, 0, 5, frame, i);
            i += 5;
            Encoding.ASCII.GetBytes(stn, 0, 3, frame, i);
            i += 3;
            Encoding.ASCII.GetBytes(obj, 0, 6, frame, i);
            i += 6;
            frame[i++] = dir;

            return Convert.ToBase64String(frame);
        }
        catch (Exception ex)
        {
            MostrarError("Error al crear mensaje Base64", ex);
            throw;
        }
    }

    private static string Fix(string value, int len, bool padLeft, char padChar = ' ')
    {
        value ??= string.Empty;
        value = value.Trim();
        if (value.Length > len)
            return value[..len];
        return padLeft ? value.PadLeft(len, padChar) : value.PadRight(len, padChar);
    }

    private static string GenerarHash(string content)
    {
        try
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(content);
            var hash = sha256.ComputeHash(bytes);
            return BitConverter.ToString(hash).Replace("-", "").ToLower();
        }
        catch (Exception ex)
        {
            MostrarError("Error al generar hash", ex);
            throw;
        }
    }

    private static void MostrarError(string mensaje, Exception ex)
    {
        AnsiConsole.WriteLine();
        AnsiConsole.Write(new Rule($"[red]{mensaje}[/]").RuleStyle("red"));

        var errorTable = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Red)
            .AddColumn("[yellow]Detalle[/]")
            .AddColumn("[red]Información[/]");

        errorTable.AddRow("Tipo", $"[red]{EscapeMarkup(ex.GetType().Name)}[/]");
        errorTable.AddRow("Mensaje", $"[red]{EscapeMarkup(ex.Message)}[/]");

        if (ex.InnerException != null)
            errorTable.AddRow("Error Interno", $"[red]{EscapeMarkup(ex.InnerException.Message)}[/]");

        if (!string.IsNullOrEmpty(ex.StackTrace))
        {
            var stackTraceShort = ex.StackTrace.Length > 200
                ? ex.StackTrace.Substring(0, 200) + "..."
                : ex.StackTrace;
            errorTable.AddRow("Stack Trace", $"[dim]{EscapeMarkup(stackTraceShort)}[/]");
        }

        AnsiConsole.Write(errorTable);
        AnsiConsole.MarkupLine("\n[dim]Presiona cualquier tecla para continuar...[/]");
    }

    private static string EscapeMarkup(string text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;

        return text.Replace("[", "[[").Replace("]", "]]");
    }
}