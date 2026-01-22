using System.Text;

namespace IconMM.Transit.MieTracker.Benchmarks.FrameBench;

public class FrameBuilder
{
    // Nota: tu método dice "Mensaje 4" pero ponía type=5.
    // Aquí parametrizamos el tipo (1,2,4,5,6) y mantenemos el layout.
    // Longitud payload fija = 39, como en tu ejemplo.
    private const int PayloadLen = 39;

    public static string CrearMensajeBase64(
        byte tipo, // 1,2,4,5,6
        string emisor, // 4 chars
        string receptor, // 4 chars
        string numeroTren, // 5 chars, PadLeft '0'
        string estacion, // 3 chars, PadRight ' '
        string objeto, // 6 chars
        char direccion, // '0' o '1'
        ushort secuencia // LSB primero
    )
    {
        var mie = Fix(emisor, 4, false);
        var see = Fix(receptor, 4, false);
        var fecha = DateTime.UtcNow.ToString("yyyyMMddHHmmss"); // 14
        var tn = Fix(numeroTren, 5, true, '0');
        var stn = Fix(estacion, 3, false);
        var obj = Fix(objeto, 6, false);
        var dir = direccion == '1' ? (byte)'1' : (byte)'0';

        var seqLSB = (byte)(secuencia & 0xFF);
        var seqMSB = (byte)((secuencia >> 8) & 0xFF);

        var frame = new byte[2 + PayloadLen];
        var i = 0;

        // [0] Longitud payload
        frame[i++] = PayloadLen;
        // [1] Tipo evento
        frame[i++] = tipo;

        // MIE (4)
        Encoding.ASCII.GetBytes(mie, 0, 4, frame, i);
        i += 4;
        // SEE (4)
        Encoding.ASCII.GetBytes(see, 0, 4, frame, i);
        i += 4;
        // Fecha (14)
        Encoding.ASCII.GetBytes(fecha, 0, 14, frame, i);
        i += 14;
        // Secuencia (2) LSB primero
        frame[i++] = seqLSB;
        frame[i++] = seqMSB;
        // TN (5)
        Encoding.ASCII.GetBytes(tn, 0, 5, frame, i);
        i += 5;
        // STN (3)
        Encoding.ASCII.GetBytes(stn, 0, 3, frame, i);
        i += 3;
        // OBJ (6)
        Encoding.ASCII.GetBytes(obj, 0, 6, frame, i);
        i += 6;
        // DIR (1)
        frame[i++] = dir;

        return Convert.ToBase64String(frame);
    }

    public static string Fix(string value, int len, bool padLeft, char padChar = ' ')
    {
        value ??= string.Empty;
        value = value.Trim();
        if (value.Length > len) return value[..len];
        return padLeft ? value.PadLeft(len, padChar) : value.PadRight(len, padChar);
    }
}