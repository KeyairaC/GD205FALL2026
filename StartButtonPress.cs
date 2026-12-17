
using UnityEngine;
using UnityEngine.EventSystems;

public class StartButtonPress : MonoBehaviour, IPointerDownHandler
{
    public FadeTransition fadeTransition;

    public void OnPointerDown(PointerEventData eventData)
    {
        fadeTransition.StartGame();
    }
}
