public class MoveUnitCommand : IGameplayCommand
{
    private readonly Unit _unit;

    public MoveUnitCommand(Unit unit)
    {
        _unit = unit;
    }

    public void Interact(Cell cell)
    {
        if (_unit == null || cell == null || cell.Unit != null)
            return;

        _unit.Move(cell);
    }
}
