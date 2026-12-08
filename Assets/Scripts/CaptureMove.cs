public class CaptureMove
{
    public Unit Attacker { get; }
    public Cell Target { get; }
    public Unit Victim { get; }

    public CaptureMove(Unit attacker, Cell target, Unit victim)
    {
        Attacker = attacker;
        Target = target;
        Victim = victim;
    }
}
