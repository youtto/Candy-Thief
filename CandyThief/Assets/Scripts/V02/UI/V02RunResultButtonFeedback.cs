using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 재도전 / 로비로. Pressed 이미지는 없고, 누르면 줄고 내려가며 살짝 어두워진다.
public sealed class V02RunResultButtonFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] float pressedScale = 0.95f;
    [SerializeField] float pressDrop = 8f;
    [SerializeField] float pressedBrightness = 0.85f;

    Button button;
    Image image;
    RectTransform rect;
    Vector2 restPosition;
    Vector3 restScale;
    Color restColor;
    bool pressed;

    void Awake()
    {
        button = GetComponent<Button>();
        image = GetComponent<Image>();
        rect = (RectTransform)transform;
        if (button != null)
            button.transition = Selectable.Transition.None;
        CacheRest();
    }

    void OnEnable()
    {
        pressed = false;
        CacheRest();
    }

    void OnDisable()
    {
        Restore();
        pressed = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (button != null && !button.interactable)
            return;
        if (!pressed)
            CacheRest();
        pressed = true;
        rect.localScale = restScale * pressedScale;
        rect.anchoredPosition = restPosition + new Vector2(0f, -pressDrop);
        if (image != null)
        {
            Color darker = restColor;
            darker.r *= pressedBrightness;
            darker.g *= pressedBrightness;
            darker.b *= pressedBrightness;
            image.color = darker;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Restore();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Restore();
    }

    void CacheRest()
    {
        if (rect == null)
            rect = (RectTransform)transform;
        if (image == null)
            image = GetComponent<Image>();
        restPosition = rect.anchoredPosition;
        restScale = rect.localScale == Vector3.zero ? Vector3.one : rect.localScale;
        restColor = image != null ? image.color : Color.white;
    }

    void Restore()
    {
        if (!pressed)
            return;
        pressed = false;
        if (rect != null)
        {
            rect.anchoredPosition = restPosition;
            rect.localScale = restScale;
        }
        if (image != null)
            image.color = restColor;
    }
}
