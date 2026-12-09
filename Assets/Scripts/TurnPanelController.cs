using TMPro;
using UnityEngine;

public class TurnPanelController : MonoBehaviour
{
    [SerializeField] private TMP_Text _turnText;

    public void UpdateTurn(Team team)
    {
        if (_turnText == null)
            return;

        _turnText.text = team == Team.Player1
            ? "Ход: Белые"
            : "Ход: Чёрные";
    }
}
