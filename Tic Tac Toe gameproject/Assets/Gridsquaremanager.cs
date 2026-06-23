using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class GridSquareManager : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private TextMeshProUGUI _oText;
    [SerializeField] private TextMeshProUGUI _xText;
    [SerializeField] private int _squareId;

    private GridSquareState currentState = GridSquareState.Empty;

    public void OnPointerClick(PointerEventData eventData)
    {
        GameManager.Instance.GridSquareClicked(_squareId);
    }

    public void SetState(GridSquareState newState)
    {
        currentState = newState;

        _oText.enabled = newState == GridSquareState.O;
        _xText.enabled = newState == GridSquareState.X;
    }

    public GridSquareState GetState()
    {
        return currentState;
    }
}

public enum GridSquareState
{
    Empty,
    X,
    O
}