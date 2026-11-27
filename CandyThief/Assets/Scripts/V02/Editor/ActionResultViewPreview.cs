using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ActionResultView))]
public sealed class ActionResultViewPreview : Editor
{
    static ActionResultView playing;
    static double lastTime;

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("효과 미리보기", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("검수 씬 또는 프리팹에서 이 결과창을 선택한 뒤 재생합니다. 재생 중 생긴 파티클과 플래시는 저장되지 않습니다.", MessageType.None);
        if (GUILayout.Button("성공 효과 미리보기"))
            Play((ActionResultView)target, true);
        if (GUILayout.Button("실패 효과 미리보기"))
            Play((ActionResultView)target, false);
    }

    static void Play(ActionResultView view, bool success)
    {
        if (view == null)
            return;

        StopWatch();
        view.PlayFeedback(success);
        if (Application.isPlaying)
            return;

        playing = view;
        lastTime = EditorApplication.timeSinceStartup;
        EditorApplication.update += Tick;
    }

    static void Tick()
    {
        if (playing == null)
        {
            StopWatch();
            return;
        }

        double now = EditorApplication.timeSinceStartup;
        float delta = Mathf.Clamp((float)(now - lastTime), 0f, 0.05f);
        lastTime = now;
        bool running = playing.TickFeedback(delta);
        SceneView.RepaintAll();
        EditorApplication.QueuePlayerLoopUpdate();
        if (!running)
            StopWatch();
    }

    static void StopWatch()
    {
        EditorApplication.update -= Tick;
        playing = null;
    }
}
