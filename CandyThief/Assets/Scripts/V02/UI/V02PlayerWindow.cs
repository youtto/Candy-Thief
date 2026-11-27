using UnityEngine;

public static class V02PlayerWindow
{
    public const int GameWidth = 1080;
    public const int GameHeight = 1920;
    const int DefaultHeight = 1080;
    const string InitKey = "V02WindowSize.v2";

    public static float Aspect => GameWidth / (float)GameHeight;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void ApplyBeforeScene()
    {
        Screen.fullScreenMode = FullScreenMode.Windowed;
        if (PlayerPrefs.GetInt(InitKey, 0) != 0)
            return;

        int height = DefaultHeight;
        int width = Mathf.Max(1, Mathf.RoundToInt(height * Aspect));
        ClampToWorkArea(ref width, ref height);
        Screen.SetResolution(width, height, FullScreenMode.Windowed);
        PlayerPrefs.SetInt(InitKey, 1);
        PlayerPrefs.Save();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void ApplyAfterScene()
    {
        var go = new GameObject("PlayerWindow");
        go.AddComponent<V02PlayerWindowFit>();
        Object.DontDestroyOnLoad(go);
    }

    public static void ClampToWorkArea(ref int width, ref int height)
    {
        RectInt work = Screen.mainWindowDisplayInfo.workArea;
        if (work.width <= 1 || work.height <= 1)
            return;

        if (height > work.height)
        {
            height = work.height;
            width = Mathf.Max(1, Mathf.RoundToInt(height * Aspect));
        }

        if (width > work.width)
        {
            width = work.width;
            height = Mathf.Max(1, Mathf.RoundToInt(width / Aspect));
        }
    }
}

sealed class V02PlayerWindowFit : MonoBehaviour
{
    int lastWidth;
    int lastHeight;

    void Start()
    {
        lastWidth = Screen.width;
        lastHeight = Screen.height;
    }

    void Update()
    {
        int width = Screen.width;
        int height = Screen.height;
        if (width == lastWidth && height == lastHeight)
            return;

        int nextWidth = width;
        int nextHeight = height;
        bool widthChanged = width != lastWidth;
        bool heightChanged = height != lastHeight;
        if (widthChanged && !heightChanged)
            nextHeight = Mathf.Max(1, Mathf.RoundToInt(width / V02PlayerWindow.Aspect));
        else if (heightChanged && !widthChanged)
            nextWidth = Mathf.Max(1, Mathf.RoundToInt(height * V02PlayerWindow.Aspect));
        else if (lastWidth > 0 && lastHeight > 0)
        {
            float widthDelta = Mathf.Abs(width - lastWidth) / (float)lastWidth;
            float heightDelta = Mathf.Abs(height - lastHeight) / (float)lastHeight;
            if (widthDelta >= heightDelta)
                nextHeight = Mathf.Max(1, Mathf.RoundToInt(width / V02PlayerWindow.Aspect));
            else
                nextWidth = Mathf.Max(1, Mathf.RoundToInt(height * V02PlayerWindow.Aspect));
        }

        V02PlayerWindow.ClampToWorkArea(ref nextWidth, ref nextHeight);
        lastWidth = nextWidth;
        lastHeight = nextHeight;
        if (nextWidth != width || nextHeight != height)
            Screen.SetResolution(nextWidth, nextHeight, FullScreenMode.Windowed);
    }
}
