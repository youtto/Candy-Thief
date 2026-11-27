using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Press feedback for the shared result Continue button.
/// Moves the button down and shortens the face so the orange lip reads as pressed.
/// </summary>
public sealed class ResultContinueButtonFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] RectTransform face;
    [SerializeField] float pressDrop = 8f;
    [SerializeField] float pressedFaceScaleY = 0.9f;

    Button button;
    RectTransform rect;
    Vector2 restPosition;
    bool pressed;

    void Awake()
    {
        button = GetComponent<Button>();
        rect = (RectTransform)transform;
        restPosition = rect.anchoredPosition;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (button != null && !button.interactable)
            return;
        pressed = true;
        rect.anchoredPosition = restPosition + new Vector2(0f, -pressDrop);
        if (face != null)
            face.localScale = new Vector3(1f, pressedFaceScaleY, 1f);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Release();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Release();
    }

    void Release()
    {
        if (!pressed)
            return;
        pressed = false;
        rect.anchoredPosition = restPosition;
        if (face != null)
            face.localScale = Vector3.one;
    }
}
