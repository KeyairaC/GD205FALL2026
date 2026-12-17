// This code allows me to place a piece in the tic tac toe game when I click a "cell" or a space in the game board.

using UnityEngine;

public class TicTacToeCell : MonoBehaviour
{
    public int spaceNumber;

    public TicTacToeManager gameManager;

    private void OnMouseDown()
    {
        gameManager.PlacePiece(spaceNumber);
    }
}