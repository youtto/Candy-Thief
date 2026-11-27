using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 검수 씬과 같은 결과창 프리팹에 PresentedResolve를 표시한다.
// 수치는 호출부가 넘긴 최종 변화량만 쓰고, 테이블을 다시 읽지 않는다.
public sealed class ActionResultView : MonoBehaviour
{
    public const string ResourcePath = "V02/UI/ActionResultView";

    [SerializeField] TextMeshProUGUI titleText;
    [SerializeField] Image headerBanner;
    [SerializeField] Sprite successBannerSprite;
    [SerializeField] Sprite failBannerSprite;
    [SerializeField] Sprite fallbackBannerSprite;
    [SerializeField] bool previewSuccess = true;
    [SerializeField] TextMeshProUGUI narrativeText;
    [SerializeField] TextMeshProUGUI leftValueText;
    [SerializeField] TextMeshProUGUI rightValueText;
    [SerializeField] Image leftPanelColor;
    [SerializeField] Image leftIcon;
    [SerializeField] Image illustrationImage;
    [SerializeField] Button continueButton;
    [SerializeField] Sprite candyIcon;
    [SerializeField] Sprite alertIcon;
    [SerializeField] Sprite fallbackIllustration;
    [SerializeField] Color candyPanelColor = new Color(1f, 0.352941f, 0.678431f, 1f);
    [SerializeField] Color alertPanelColor = new Color(0.93f, 0.45f, 0.48f, 1f);
    [SerializeField] Color successTitleColor = new Color(0.22f, 0.45f, 0.28f, 1f);
    [SerializeField] Color failTitleColor = new Color(0.62f, 0.18f, 0.22f, 1f);
    [SerializeField] Sprite[] burstSprites;
    [SerializeField] int burstCount = 12;
    [SerializeField] float burstSpread = 220f;
    [SerializeField] float burstDuration = 0.7f;
    [SerializeField] float burstStartSize = 36f;
    [SerializeField] float burstEndSize = 56f;
    [SerializeField] Color flashColor = new Color(1f, 0.270588f, 0.270588f, 1f);
    [SerializeField] float flashMaxAlpha = 0.25f;
    [SerializeField] float flashFadeIn = 0.05f;
    [SerializeField] float flashHold = 0.08f;
    [SerializeField] float flashFadeOut = 0.25f;
    [SerializeField] float shakeDistance = 12f;
    [SerializeField] float shakeDuration = 0.35f;
    [SerializeField] int shakeCount = 3;
    [SerializeField] bool vibrationEnabled = true;
    [SerializeField] float vibrationDuration = 0.12f;

    RectTransform rectTransformCache;
    Vector2 restPosition;
    bool restStored;
    bool feedbackPlaying;
    bool feedbackSuccess;
    float feedbackTime;
    RectTransform burstRoot;
    Image flashImage;
    readonly List<BurstBit> bits = new List<BurstBit>();

    struct BurstBit
    {
        public RectTransform Rect;
        public Image Image;
        public float Angle;
        public float Spin;
        public float Distance;
    }

    public Button ContinueButton { get { return continueButton; } }

    public void SetContinueHandler(UnityAction handler)
    {
        if (continueButton == null)
            return;
        continueButton.onClick.RemoveListener(handler);
        continueButton.onClick.AddListener(handler);
    }

    public void SetContinueVisible(bool visible)
    {
        if (continueButton != null)
            continueButton.gameObject.SetActive(visible);
    }

    public void Apply(PresentedResolve resolve, string narrative, Sprite illustration)
    {
        bool success = resolve != null && resolve.Success;
        int candy = resolve != null ? resolve.CandyDelta : 0;
        int alert = resolve != null ? resolve.AlertDelta : 0;
        int turn = resolve != null ? resolve.TurnDelta : 0;

        SetText(titleText, success ? "성공!" : "실패!");
        if (titleText != null)
            titleText.color = success ? successTitleColor : failTitleColor;
        ShowBanner(success);
        PlayFeedback(success);
        SetText(narrativeText, narrative ?? string.Empty);
        SetText(leftValueText, LeftLabel(success, candy, alert));
        SetText(rightValueText, TurnLabel(turn));

        if (leftPanelColor != null)
            leftPanelColor.color = success ? candyPanelColor : alertPanelColor;
        if (leftIcon != null)
        {
            leftIcon.sprite = success ? candyIcon : alertIcon;
            leftIcon.preserveAspect = true;
            leftIcon.color = Color.white;
            leftIcon.enabled = leftIcon.sprite != null;
        }
        if (illustrationImage != null)
        {
            Sprite shown = illustration != null ? illustration : fallbackIllustration;
            illustrationImage.sprite = shown;
            illustrationImage.color = Color.white;
            illustrationImage.enabled = shown != null;
        }
    }

    public void ShowBanner(bool success)
    {
        Sprite banner = success ? successBannerSprite : failBannerSprite;
        if (headerBanner != null && banner != null)
        {
            headerBanner.sprite = banner;
            headerBanner.preserveAspect = true;
            headerBanner.color = Color.white;
            headerBanner.enabled = true;
            if (titleText != null)
                titleText.gameObject.SetActive(false);
            return;
        }

        if (headerBanner != null && fallbackBannerSprite != null)
        {
            headerBanner.sprite = fallbackBannerSprite;
            headerBanner.preserveAspect = false;
            headerBanner.color = Color.white;
            headerBanner.enabled = true;
        }
        if (titleText != null)
            titleText.gameObject.SetActive(true);
    }

    void OnValidate()
    {
        if (Application.isPlaying)
            return;
        ShowBanner(previewSuccess);
    }

    void OnDisable()
    {
        StopFeedback();
    }

    void Update()
    {
        if (feedbackPlaying)
            TickFeedback(Time.unscaledDeltaTime);
    }

    public void PlayFeedback(bool success)
    {
        StopFeedback();
        RectTransform rect = ViewRect();
        if (rect != null)
        {
            restPosition = rect.anchoredPosition;
            restStored = true;
        }

        feedbackSuccess = success;
        feedbackTime = 0f;
        feedbackPlaying = true;
        if (success)
            BeginBurst();
        else
        {
            EnsureFlash();
            PulseVibration();
        }
        TickFeedback(0f);
    }

    public bool TickFeedback(float deltaTime)
    {
        if (!feedbackPlaying)
            return false;

        feedbackTime += Mathf.Max(0f, deltaTime);
        if (feedbackSuccess)
            TickBurst();
        else
        {
            TickFlash();
            TickShake();
            TickVibration();
        }

        if (feedbackTime < FeedbackDuration())
            return true;

        StopFeedback();
        return false;
    }

    public void StopFeedback()
    {
        feedbackPlaying = false;
        ClearBurst();
        HideFlash();
        StopVibration();
        if (restStored)
        {
            RectTransform rect = ViewRect();
            if (rect != null)
                rect.anchoredPosition = restPosition;
        }
    }

    float FeedbackDuration()
    {
        if (feedbackSuccess)
            return Mathf.Max(0.05f, burstDuration);
        return Mathf.Max(shakeDuration, flashFadeIn + flashHold + flashFadeOut, vibrationDuration);
    }

    void BeginBurst()
    {
        if (headerBanner == null)
            return;
        RectTransform banner = headerBanner.rectTransform;
        burstRoot = CreateRect("SuccessBurst", banner.parent);
        burstRoot.SetSiblingIndex(banner.GetSiblingIndex());
        burstRoot.anchorMin = banner.anchorMin;
        burstRoot.anchorMax = banner.anchorMax;
        burstRoot.pivot = new Vector2(0.5f, 0.5f);
        Vector2 center = banner.anchoredPosition;
        center.x += (0.5f - banner.pivot.x) * banner.sizeDelta.x;
        center.y += (0.5f - banner.pivot.y) * banner.sizeDelta.y;
        burstRoot.anchoredPosition = center;
        burstRoot.sizeDelta = Vector2.zero;

        int count = Mathf.Clamp(burstCount, 1, 24);
        for (int i = 0; i < count; i++)
        {
            Sprite sprite = BurstSpriteAt(i);
            if (sprite == null)
                continue;
            RectTransform bitRect = CreateRect("Bit", burstRoot);
            Image image = bitRect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
            image.color = Color.white;
            float along = count == 1 ? 0.5f : i / (float)(count - 1);
            float angle = Mathf.Lerp(15f, 165f, along) + UnityEngine.Random.Range(-8f, 8f);
            bits.Add(new BurstBit
            {
                Rect = bitRect,
                Image = image,
                Angle = angle,
                Spin = UnityEngine.Random.Range(-180f, 180f),
                Distance = burstSpread * UnityEngine.Random.Range(0.75f, 1f)
            });
        }
    }

    void TickBurst()
    {
        float duration = Mathf.Max(0.05f, burstDuration);
        float u = Mathf.Clamp01(feedbackTime / duration);
        float travel = 1f - (1f - u) * (1f - u);
        float size = Mathf.Lerp(burstStartSize, burstEndSize, u);
        for (int i = 0; i < bits.Count; i++)
        {
            BurstBit bit = bits[i];
            if (bit.Rect == null)
                continue;
            float radians = bit.Angle * Mathf.Deg2Rad;
            bit.Rect.anchoredPosition = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * (bit.Distance * travel);
            bit.Rect.sizeDelta = new Vector2(size, size);
            bit.Rect.localRotation = Quaternion.Euler(0f, 0f, bit.Spin * u);
            if (bit.Image != null)
                bit.Image.color = new Color(1f, 1f, 1f, 1f - u);
        }
    }

    void ClearBurst()
    {
        bits.Clear();
        Discard(burstRoot != null ? burstRoot.gameObject : null);
        burstRoot = null;
    }

    Sprite BurstSpriteAt(int index)
    {
        if (burstSprites == null || burstSprites.Length == 0)
            return null;
        for (int step = 0; step < burstSprites.Length; step++)
        {
            Sprite sprite = burstSprites[(index + step) % burstSprites.Length];
            if (sprite != null)
                return sprite;
        }
        return null;
    }

    void EnsureFlash()
    {
        if (flashImage != null)
            return;
        RectTransform parent = transform.parent as RectTransform;
        if (parent == null)
            parent = ViewRect();
        RectTransform flashRect = CreateRect("FailFlash", parent);
        if (parent == transform)
            flashRect.SetAsFirstSibling();
        else
            flashRect.SetSiblingIndex(transform.GetSiblingIndex());
        flashRect.anchorMin = Vector2.zero;
        flashRect.anchorMax = Vector2.one;
        flashRect.offsetMin = Vector2.zero;
        flashRect.offsetMax = Vector2.zero;
        flashRect.pivot = new Vector2(0.5f, 0.5f);
        flashImage = flashRect.gameObject.AddComponent<Image>();
        flashImage.raycastTarget = false;
        flashImage.color = new Color(flashColor.r, flashColor.g, flashColor.b, 0f);
    }

    void TickFlash()
    {
        if (flashImage == null)
            return;
        float fadeIn = Mathf.Max(0.01f, flashFadeIn);
        float hold = Mathf.Max(0f, flashHold);
        float fadeOut = Mathf.Max(0.01f, flashFadeOut);
        float alpha;
        if (feedbackTime < fadeIn)
            alpha = flashMaxAlpha * (feedbackTime / fadeIn);
        else if (feedbackTime < fadeIn + hold)
            alpha = flashMaxAlpha;
        else
            alpha = flashMaxAlpha * (1f - Mathf.Clamp01((feedbackTime - fadeIn - hold) / fadeOut));
        flashImage.color = new Color(flashColor.r, flashColor.g, flashColor.b, Mathf.Clamp01(alpha));
    }

    void HideFlash()
    {
        if (flashImage == null)
            return;
        flashImage.color = new Color(flashColor.r, flashColor.g, flashColor.b, 0f);
        Discard(flashImage.gameObject);
        flashImage = null;
    }

    void TickShake()
    {
        RectTransform rect = ViewRect();
        if (rect == null || !restStored)
            return;
        float duration = Mathf.Max(0.05f, shakeDuration);
        float u = Mathf.Clamp01(feedbackTime / duration);
        int swings = Mathf.Max(1, shakeCount);
        float offset = Mathf.Sin(u * swings * Mathf.PI * 2f) * shakeDistance * (1f - u);
        rect.anchoredPosition = restPosition + new Vector2(offset, 0f);
    }

    void PulseVibration()
    {
        if (!vibrationEnabled)
            return;
        try
        {
#if UNITY_ANDROID || UNITY_IOS
            Handheld.Vibrate();
#endif
            Gamepad pad = Gamepad.current;
            if (pad != null)
                pad.SetMotorSpeeds(0.25f, 0.45f);
        }
        catch (Exception)
        {
            StopVibration();
        }
    }

    void TickVibration()
    {
        if (feedbackTime >= vibrationDuration)
            StopVibration();
    }

    void StopVibration()
    {
        try
        {
            Gamepad pad = Gamepad.current;
            if (pad != null)
                pad.SetMotorSpeeds(0f, 0f);
        }
        catch (Exception)
        {
        }
    }

    RectTransform CreateRect(string name, Transform parent)
    {
        RectTransform rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.localScale = Vector3.one;
        rect.gameObject.hideFlags = HideFlags.HideAndDontSave;
        return rect;
    }

    void Discard(GameObject go)
    {
        if (go == null)
            return;
        if (Application.isPlaying)
            Destroy(go);
        else
            DestroyImmediate(go);
    }

    RectTransform ViewRect()
    {
        if (rectTransformCache == null)
            rectTransformCache = transform as RectTransform;
        return rectTransformCache;
    }

    public static string LeftLabel(bool success, int candyDelta, int alertDelta)
    {
        return success
            ? "획득 사탕 " + Signed(candyDelta)
            : "위험도 " + Signed(alertDelta);
    }

    public static string TurnLabel(int turnDelta)
    {
        return "턴 " + Signed(turnDelta);
    }

    public static string NarrativeOf(PresentedResolve resolve, string body)
    {
        body = body ?? string.Empty;
        if (resolve == null || string.IsNullOrEmpty(resolve.DisplayName))
            return body;
        string prefix = resolve.DisplayName + "\n";
        if (body.StartsWith(prefix, StringComparison.Ordinal))
            return body.Substring(prefix.Length);
        return body;
    }

    public static string Signed(int value)
    {
        if (value > 0)
            return "+" + value.ToString();
        if (value == 0)
            return "+0";
        return value.ToString();
    }

    static void SetText(TextMeshProUGUI label, string value)
    {
        if (label != null)
            label.text = value ?? string.Empty;
    }
}
