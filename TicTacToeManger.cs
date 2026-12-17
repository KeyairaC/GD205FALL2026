// This code is the entire manager for the game, it keeps track of board, has direct places for the pieces, checks for wins, draws, switches players and resets the board when needed.


using UnityEngine;

public class TicTacToeManager : MonoBehaviour
{
    public GameObject xPrefab;
    public GameObject circlePrefab;

    // 16 spaces for a 4 on 4 board
    // 0 = empty
    // 1 = X
    // 2 = Circle
    private int[] board = new int[16];

    private int currentPlayer = 1;
    private bool gameOver = false;

    void Start()
    {
        ResetBoard();
    }

    public void PlacePiece(int space)
    {
        if (gameOver)
            return;

        // Don't allow a piece on an occupied space
        if (board[space] != 0)
            return;

        // Record the move
        board[space] = currentPlayer;

        // Create the correct piece
        if (currentPlayer == 1)
        {
            Instantiate(xPrefab, GetSpacePosition(space), Quaternion.identity);
        }
        else
        {
            Instantiate(circlePrefab, GetSpacePosition(space), Quaternion.identity);
        }

        // Check for a winner
        if (CheckWin())
        {
            gameOver = true;

            if (currentPlayer == 1)
                Debug.Log("X Wins!");
            else
                Debug.Log("Circle Wins!");

            return;
        }

        // Check for a draw
        if (CheckDraw())
        {
            gameOver = true;
            Debug.Log("It's a Draw!");
            return;
        }

        // Switch players
        if (currentPlayer == 1)
            currentPlayer = 2;
        else
            currentPlayer = 1;
    }

    bool CheckWin()
    {
        // Horizontal win!
        for (int row = 0; row < 4; row++)
        {
            int start = row * 4;

            if (board[start] != 0 &&
                board[start] == board[start + 1] &&
                board[start] == board[start + 2] &&
                board[start] == board[start + 3])
            {
                return true;
            }
        }

        // Vertical win!
        for (int column = 0; column < 4; column++)
        {
            if (board[column] != 0 &&
                board[column] == board[column + 4] &&
                board[column] == board[column + 8] &&
                board[column] == board[column + 12])
            {
                return true;
            }
        }

        // Diagonal: top-left to bottom-right
        if (board[0] != 0 &&
            board[0] == board[5] &&
            board[0] == board[10] &&
            board[0] == board[15])
        {
            return true;
        }

        // Diagonal: top-right to bottom-left
        if (board[3] != 0 &&
            board[3] == board[6] &&
            board[3] == board[9] &&
            board[3] == board[12])
        {
            return true;
        }

        return false;
    }

    bool CheckDraw()
    {
        for (int i = 0; i < board.Length; i++)
        {
            if (board[i] == 0)
                return false;
        }

        return true;
    }

    Vector3 GetSpacePosition(int space)
    {
        // 16 space board positions
        Vector3[] positions =
        {
            // Top row 
            new Vector3(277.98f,  0.5f, -82.4f),
            new Vector3(296.1f,  0.5f, -83.5f),
            new Vector3( 314.5f,  2.8f, -83.2f),
            new Vector3( 333.7f,  1.6f, -83.6f),

            // Second row
            new Vector3(277.7f,  1.2f, -102.6f),
            new Vector3(296f,  3.1f, -102.8f),
            new Vector3( 313.8f,  4.2f, -102.6f),
            new Vector3( 333.3f,  3.2f, -102.6f),

            // Third row
            new Vector3(277.8f, 1f, -121.9f),
            new Vector3(295.5f, 2f, -122f),
            new Vector3( 315f, 2.6f, -121.7f),
            new Vector3( 333.5f, 1.5f, -121.7f),

            // Bottom row
            new Vector3(278f, 1.9f, -140.9f),
            new Vector3(295.8f, 3.3f, -140.8f),
            new Vector3( 315f, 2.3f, -141.3f),
            new Vector3( 333.5f, 1.4f, -141.2f)
        };

        return positions[space];
    }

    public void ResetBoard()
    {
        //Reseting board
        for (int i = 0; i < board.Length; i++)
        {
            board[i] = 0;
        }

        currentPlayer = 1;
        gameOver = false;
    }
}