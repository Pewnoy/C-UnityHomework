public class SelectUnitCommand : IGameplayCommand
{
    private readonly Team _currentTeam;

    public SelectUnitCommand(Team currentTeam)
    {
        _currentTeam = currentTeam;
    }

    public void Interact(Cell cell)
    {
        if (cell == null || cell.Unit == null)
            return;

        if (cell.Unit.Team != _currentTeam)
            return;

        cell.Unit.SetSelected(true);
    }
}
