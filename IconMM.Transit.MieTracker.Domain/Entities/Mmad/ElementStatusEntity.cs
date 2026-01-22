namespace IconMM.Transit.MieTracker.Domain.Entities.Mmad;

public class ElementStatusEntity
{
    private int _line;

    public required int Lin
    {
        get => _line;
        set => _line = value + 1;
    }

    public required string Nem { get; set; }
    public required string Elem { get; set; }
    public required int Tipo { get; set; }
    public required int Est { get; set; }
}