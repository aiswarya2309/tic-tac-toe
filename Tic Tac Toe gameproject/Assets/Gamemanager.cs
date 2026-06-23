using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private GridManager _gridManager;

    private Turn currentTurn;

    private GridSquareState _playerSquareState;
    private GridSquareState _enemySquareState;

    private void Awake()
    {
        Instance = this;
        StartNewGame();
    }

    private void StartNewGame()
    {
        _gridManager.ResetGrid();

        _playerSquareState = GridSquareState.X;
        _enemySquareState = GridSquareState.O;

        currentTurn = Turn.Player;
    }

    private void ProcessTurn(Turn turn, int selectedSquare)
    {
        if (_gridManager.GetSquareState(selectedSquare) != GridSquareState.Empty)
            return;

        GridSquareState state =
            turn == Turn.Player
            ? _playerSquareState
            : _enemySquareState;

        _gridManager.SetSpecificSquare(state, selectedSquare);

        bool isGameOver = CheckIfGameOver();

        currentTurn =
            currentTurn == Turn.Player
            ? Turn.Enemy
            : Turn.Player;
            Debug.Log("Next Turn = " + currentTurn);
        
    }
     
     private bool CheckIfGameOver()
    {
        // TODO: implement game over logic.
        return false;
    }

    public void GridSquareClicked(int clickedSquare)
    {
        Debug.Log("Square Clicked : " + clickedSquare);

        ProcessTurn(currentTurn, clickedSquare);
    }
}

public enum Turn
{
    Player,
    Enemy
}