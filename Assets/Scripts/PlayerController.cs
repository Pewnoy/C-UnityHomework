using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private bool _isProcessingMove;

    public bool IsProcessingMove => _isProcessingMove;

    public void ExecuteCommand(IGameplayCommand command, Cell cell)
    {
        if (_isProcessingMove || command == null || cell == null)
            return;

        command.Interact(cell);
    }

    public void BeginMove()
    {
        _isProcessingMove = true;
    }

    public void CompleteMove()
    {
        _isProcessingMove = false;
    }
}
