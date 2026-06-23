using UnityEngine;

public class GridManager : MonoBehaviour
{
    [SerializeField] private GridSquareManager[] _grid;

    private void Awake()
    {
        ResetGrid();
    }

    public void ResetGrid()
    {
        foreach (GridSquareManager square in _grid)
        {
            square.SetState(GridSquareState.Empty);
        }
    }

    public void SetSpecificSquare(GridSquareState state, int square)
    {
        _grid[square].SetState(state);
    }

    public GridSquareState GetSquareState(int square)
    {
        return _grid[square].GetState();
    }
}