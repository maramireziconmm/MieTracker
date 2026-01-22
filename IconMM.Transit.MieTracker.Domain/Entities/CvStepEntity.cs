namespace IconMM.Transit.MieTracker.Domain.Entities;

public class CvStepEntity
{
    public string Id { get; set; } = string.Empty;
    public string Train { get; set; } = string.Empty;
    public string CvStart { get; set; } = string.Empty;
    public string CvType { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;
    public string Line { get; set; } = string.Empty;
    public DateTime DateTime { get; set; } = DateTime.Now;
}