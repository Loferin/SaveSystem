using UnityEngine;
using UnityEngine.EventSystems;

public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private ClickerGame game;

    public void OnPointerDown(PointerEventData eventData)
    {
        game.StartHold();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        game.EndHold();
    }
}