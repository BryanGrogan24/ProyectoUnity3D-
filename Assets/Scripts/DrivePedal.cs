using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public sealed class DrivePedal : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private PlayerController player;
    [SerializeField] private bool brake;
    [SerializeField] private Color activeColor = Color.white;
    private Image surface;
    private Color idleColor;
    private int pointer = int.MinValue;

    private void Awake()
    {
        surface = GetComponent<Image>();
        idleColor = surface.color;
    }

    private void Update()
    {
        if (player == null) return;
        bool pressed = brake ? player.Braking : player.Accelerating;
        surface.color = pressed ? activeColor : idleColor;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || pointer != int.MinValue)
            return;
        pointer = eventData.pointerId;
        SetPressed(true);
    }

    public void OnPointerUp(PointerEventData eventData) => Release(eventData);
    public void OnPointerExit(PointerEventData eventData) => Release(eventData);
    private void OnDisable()
    {
        pointer = int.MinValue;
        SetPressed(false);
    }

    private void Release(PointerEventData eventData)
    {
        if (eventData.pointerId != pointer) return;
        pointer = int.MinValue;
        SetPressed(false);
    }

    private void SetPressed(bool pressed)
    {
        if (player == null) return;
        if (brake) player.SetBrake(pressed);
        else player.SetAccelerator(pressed);
    }
}
