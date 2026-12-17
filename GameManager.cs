
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int score = 0;
    public bool gameOver = false;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    public void CollectPlanet()
    {
        if (gameOver) return;

        score += 1;
    }

    public void LoseGame()
    {
        if (gameOver) return;

        gameOver = true;
        StartCoroutine(RestartGame());
    }

    IEnumerator RestartGame()
    {
        yield return new WaitForSecondsRealtime(2f);

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 28;
        style.normal.textColor = Color.white;
        style.fontStyle = FontStyle.Bold;

        GUI.Label(
            new Rect(20, 20, 300, 50),
            "Planets Collected: " + score,
            style
        );

        if (gameOver)
        {
            style.fontSize = 42;
            style.alignment = TextAnchor.MiddleCenter;

            GUI.Label(
                new Rect(0, Screen.height / 2 - 50,
                Screen.width, 100),
                "YOU LOST! Restarting...",
                style
            );
        }
    }
}
