namespace IconMM.Transit.MieTracker.Infrastructure.Messaging._Utils;

public class AckValidator
{
    public static int FrameType(byte[] frame)
    {
        try
        {
            return frame[1];
        }
        catch (Exception)
        {
            return 0;
        }
    }

    public static int FrameSize(byte[] frame)
    {
        try
        {
            return frame[0];
        }
        catch (Exception)
        {
            return 0;
        }
    }
}