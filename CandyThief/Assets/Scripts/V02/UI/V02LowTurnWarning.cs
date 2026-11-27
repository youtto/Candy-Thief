using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// 남은 턴이 처음 5 이하가 된 뒤, 행동 결과를 닫으면 한 번 보여주는 경고.
// 확인은 이 팝업만 닫는다. 턴·사탕·위험도·페이즈는 바꾸지 않는다.
public sealed class V02LowTurnWarning : MonoBehaviour
{
    public const string TitleCopy = "슬슬 도망갈 시간!";
    public const string BodyCopy = "남은 턴이 얼마 없어! 사탕은 이쯤 챙기고 탈출을 준비하자!";
    public const string ConfirmCopy = "알겠어!";
    public const string TurnsCaptionCopy = "남은 턴";

    static readonly Color Coral = new Color(0.91f, 0.36f, 0.35f, 1f);
    static readonly Color Gold = new Color(1f, 0.84f, 0.35f, 1f);
    static readonly Color Vanilla = new Color(1f, 0.96f, 0.88f, 1f);
    static readonly Color Brown = new Color(0.29f, 0.18f, 0.14f, 1f);
    static readonly Color Dim = new Color(0.16f, 0.08f, 0.08f, 0.62f);

    [SerializeField] RectTransform card;
    [SerializeField] RectTransform icon;
    [SerializeField] TextMeshProUGUI titleText;
    [SerializeField] TextMeshProUGUI captionText;
    [SerializeField] TextMeshProUGUI turnsText;
    [SerializeField] TextMeshProUGUI bodyText;
    [SerializeField] Button confirmButton;
    [SerializeField] Image iconImage;

    Coroutine routine;

    public bool IsOpen { get { return gameObject.activeSelf; } }
    public string Title { get { return titleText != null ? titleText.text : string.Empty; } }
    public string Body { get { return bodyText != null ? bodyText.text : string.Empty; } }
    public string TurnsCaption { get { return captionText != null ? captionText.text : string.Empty; } }
    public string TurnsValue { get { return turnsText != null ? turnsText.text : string.Empty; } }
    public string ConfirmLabel { get { return ConfirmText(); } }
    public Button ConfirmButton { get { return confirmButton; } }

    public static V02LowTurnWarning Ensure(RectTransform parent)
    {
        Transform found = parent.Find("LowTurnWarning");
        V02LowTurnWarning view = found != null ? found.GetComponent<V02LowTurnWarning>() : null;
        bool created = view == null;
        if (created)
        {
            RectTransform overlay = V02Ui.CreatePanel("LowTurnWarning", parent, Dim);
            view = overlay.gameObject.AddComponent<V02LowTurnWarning>();
        }

        view.EnsureBuilt();
        if (created)
            view.gameObject.SetActive(false);
        return view;
    }

    public void Open(int turns, Sprite hourglass, UnityAction onConfirm)
    {
        EnsureBuilt();
        if (titleText != null)
            titleText.text = TitleCopy;
        if (captionText != null)
            captionText.text = TurnsCaptionCopy;
        if (turnsText != null)
            turnsText.text = turns.ToString();
        if (bodyText != null)
            bodyText.text = BodyCopy;
        if (iconImage != null && hourglass != null)
        {
            iconImage.sprite = hourglass;
            iconImage.color = Color.white;
            iconImage.preserveAspect = true;
        }

        if (confirmButton != null)
        {
            confirmButton.onClick.RemoveAllListeners();
            if (onConfirm != null)
                confirmButton.onClick.AddListener(onConfirm);
            TextMeshProUGUI label = confirmButton.GetComponentInChildren<TextMeshProUGUI>(true);
            if (label != null)
                label.text = ConfirmCopy;
        }

        gameObject.SetActive(true);
        transform.SetAsLastSibling();
        PlayIntro();
    }

    public void Close()
    {
        StopIntro();
        Snap();
        gameObject.SetActive(false);
    }

    void EnsureBuilt()
    {
        if (card != null)
            return;

        RectTransform shadow = V02Ui.CreatePanel("Shadow", transform, new Color(Brown.r, Brown.g, Brown.b, 0.28f));
        V02Ui.SetAnchors(shadow, new Vector2(0.08f, 0.16f), new Vector2(0.94f, 0.80f), Vector2.zero, Vector2.zero);

        card = V02Ui.CreatePanel("Card", transform, Vanilla);
        V02Ui.SetAnchors(card, new Vector2(0.07f, 0.18f), new Vector2(0.93f, 0.82f), Vector2.zero, Vector2.zero);
        Outline cardEdge = card.gameObject.AddComponent<Outline>();
        cardEdge.effectColor = Brown;
        cardEdge.effectDistance = new Vector2(6f, -6f);

        RectTransform banner = V02Ui.CreatePanel("Banner", card, Coral);
        V02Ui.SetAnchors(banner, new Vector2(0.06f, 0.78f), new Vector2(0.94f, 0.95f), Vector2.zero, Vector2.zero);
        titleText = V02Ui.CreateText("Title", banner, TitleCopy, 40f, Color.white, TextAlignmentOptions.Center);
        V02Ui.Stretch(titleText.rectTransform);
        titleText.fontStyle = FontStyles.Bold;
        titleText.enableAutoSizing = true;
        titleText.fontSizeMin = 28f;
        titleText.fontSizeMax = 44f;
        Outline titleEdge = titleText.gameObject.AddComponent<Outline>();
        titleEdge.effectColor = Brown;
        titleEdge.effectDistance = new Vector2(2f, -2f);

        RectTransform badge = V02Ui.CreatePanel("Badge", card, Gold);
        V02Ui.SetAnchors(badge, new Vector2(0.36f, 0.58f), new Vector2(0.64f, 0.76f), Vector2.zero, Vector2.zero);
        icon = badge;
        iconImage = badge.GetComponent<Image>();
        iconImage.preserveAspect = true;

        captionText = V02Ui.CreateText("Caption", card, TurnsCaptionCopy, 32f, Brown, TextAlignmentOptions.Center);
        V02Ui.SetAnchors(captionText.rectTransform, new Vector2(0.1f, 0.50f), new Vector2(0.9f, 0.57f), Vector2.zero, Vector2.zero);
        captionText.enableAutoSizing = true;
        captionText.fontSizeMin = 24f;
        captionText.fontSizeMax = 36f;

        turnsText = V02Ui.CreateText("Turns", card, "0", 96f, Coral, TextAlignmentOptions.Center);
        V02Ui.SetAnchors(turnsText.rectTransform, new Vector2(0.12f, 0.34f), new Vector2(0.88f, 0.49f), Vector2.zero, Vector2.zero);
        turnsText.fontStyle = FontStyles.Bold;
        turnsText.enableAutoSizing = true;
        turnsText.fontSizeMin = 64f;
        turnsText.fontSizeMax = 108f;
        Outline numberEdge = turnsText.gameObject.AddComponent<Outline>();
        numberEdge.effectColor = Gold;
        numberEdge.effectDistance = new Vector2(3f, -3f);

        bodyText = V02Ui.CreateText("Body", card, BodyCopy, 30f, Brown, TextAlignmentOptions.Center);
        V02Ui.SetAnchors(bodyText.rectTransform, new Vector2(0.08f, 0.20f), new Vector2(0.92f, 0.33f), Vector2.zero, Vector2.zero);
        bodyText.enableAutoSizing = true;
        bodyText.fontSizeMin = 22f;
        bodyText.fontSizeMax = 32f;

        confirmButton = V02Ui.CreateButton("Confirm", card, ConfirmCopy, Gold, null);
        V02Ui.SetAnchors((RectTransform)confirmButton.transform, new Vector2(0.14f, 0.05f), new Vector2(0.86f, 0.18f), Vector2.zero, Vector2.zero);
        TextMeshProUGUI confirmLabel = confirmButton.GetComponentInChildren<TextMeshProUGUI>(true);
        if (confirmLabel != null)
        {
            confirmLabel.fontStyle = FontStyles.Bold;
            confirmLabel.enableAutoSizing = true;
            confirmLabel.fontSizeMin = 28f;
            confirmLabel.fontSizeMax = 42f;
        }
    }

    string ConfirmText()
    {
        if (confirmButton == null)
            return string.Empty;
        TextMeshProUGUI label = confirmButton.GetComponentInChildren<TextMeshProUGUI>(true);
        return label != null ? label.text : string.Empty;
    }

    void PlayIntro()
    {
        StopIntro();
        Snap();
        if (!isActiveAndEnabled || !Application.isPlaying)
            return;
        routine = StartCoroutine(Intro());
    }

    IEnumerator Intro()
    {
        float duration = 0.32f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float u = Mathf.Clamp01(elapsed / duration);
            if (card != null)
                card.localScale = Vector3.one * EaseOutBack(u);
            if (icon != null)
            {
                float shake = (1f - u) * 8f * Mathf.Sin(u * Mathf.PI * 3f);
                icon.localRotation = Quaternion.Euler(0f, 0f, shake);
            }

            if (turnsText != null)
            {
                float pop = u < 0.65f ? Mathf.Lerp(0.86f, 1.12f, u / 0.65f) : Mathf.Lerp(1.12f, 1f, (u - 0.65f) / 0.35f);
                turnsText.rectTransform.localScale = new Vector3(pop, pop, 1f);
            }

            yield return null;
        }

        Snap();
        routine = null;
    }

    void StopIntro()
    {
        if (routine == null)
            return;
        StopCoroutine(routine);
        routine = null;
    }

    void Snap()
    {
        if (card != null)
            card.localScale = Vector3.one;
        if (icon != null)
            icon.localRotation = Quaternion.identity;
        if (turnsText != null)
            turnsText.rectTransform.localScale = Vector3.one;
    }

    static float EaseOutBack(float u)
    {
        const float c1 = 1.4f;
        const float c3 = c1 + 1f;
        float t = u - 1f;
        return 1f + c3 * t * t * t + c1 * t * t;
    }
}
