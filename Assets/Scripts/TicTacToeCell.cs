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