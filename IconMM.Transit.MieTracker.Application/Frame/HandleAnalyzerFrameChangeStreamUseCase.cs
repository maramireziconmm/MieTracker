using System.Globalization;
using System.Xml.Serialization;
using IconMM.Transit.MieTracker.Domain.Application.CvStep;
using IconMM.Transit.MieTracker.Domain.Application.Frame;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Entities.Mmad;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Frame;

public class HandleAnalyzerFrameChangeStreamUseCase : IHandleAnalyzerFrameChangeStreamUseCase
{
    private readonly ICreateCvStepEntityUseCase _createCvStepEntityUseCase;
    private readonly ILogger<HandleAnalyzerFrameChangeStreamUseCase> _logger;
    private readonly XmlSerializer _serializer;

    public HandleAnalyzerFrameChangeStreamUseCase(ICreateCvStepEntityUseCase createCvStepEntityUseCase,
        ILogger<HandleAnalyzerFrameChangeStreamUseCase> logger,
        [FromKeyedServices("MMAD_CTCSE_SERIALIZER")]
        XmlSerializer serializer)
    {
        _createCvStepEntityUseCase = createCvStepEntityUseCase;
        _logger = logger;
        _serializer = serializer;
    }

    public async Task ExecuteAsync(FrameEntity entity)
    {
        try
        {
            using var reader = new StringReader(entity.Content);
            var message = _serializer.Deserialize(reader) as CtcMessageEntity;

            if (message?.OlCv is null) return;

            await _createCvStepEntityUseCase.ExecuteAsync(new CvStepEntity
            {
                CvStart = message.OlCv.CV,
                Train = message.OlCv.Tren,
                DateTime = DateTime.ParseExact(message.OlCv.Hora, "yyyyMMddHHmmss", CultureInfo.InvariantCulture),
                Direction = message.OlCv.Sentido.ToString(),
                Line = message.OlCv.Linea.ToString()
            });

            _logger.LogInformation(
                "CvStepEntity created for train {Train}, direction {Dir} and line {Line}",
                message.OlCv.Tren, message.OlCv.Sentido, message.OlCv.Linea);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reading frame content: {Content}",
                entity.Content);
        }
    }
}