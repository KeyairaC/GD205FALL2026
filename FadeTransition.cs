
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class FadeTransition : MonoBehaviour
{
    public CanvasGroup fadeGroup;
    public string gameSceneName = "GameScene";
    public float fadeDuration = 5f;
    public bool fadeInOnStart = false;

    private bool isTransitioning = false;

    void Start()
    {
        if (fadeGroup == null)
        {
            fadeGroup = GetComponent<CanvasGroup>();
        }

        if (fadeInOnStart)
        {
            fadeGroup.alpha = 1f;
            fadeGroup.blocksRaycasts = true;
            StartCoroutine(FadeScreen(1f, 0f));
        }
        else
        {
            fadeGroup.alpha = 0f;
            fadeGroup.blocksRaycasts = false;
        }
    }

    public void StartGame()
    {
        if (!isTransitioning)
        {
            StartCoroutine(FadeOutAndLoad());
        }
    }

    IEnumerator FadeOutAndLoad()
    {
        isTransitioning = true;
        fadeGroup.blocksRaycasts = true;

        yield return StartCoroutine(FadeScreen(0f, 1f));

        SceneManager.LoadScene(gameSceneName);
    }

    IEnumerator FadeScreen(float startAlpha, float endAlpha)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            fadeGroup.alpha = Mathf.Lerp(
                startAlpha,
                endAlpha,
                elapsed / fadeDuration
            );

            yield return null;
        }

        fadeGroup.alpha = endAlpha;

        if (endAlpha == 0f)
        {
            fadeGroup.blocksRaycasts = false;
        }
    }
}
