using UnityEditor;
using UnityEditor.SceneManagement;

public static class ActionResultReviewBuilder
{
    const string ScenePath = "Assets/Scenes/V02/Review/ActionResultReview.unity";

    [MenuItem("Candy Thief/Review/Open Action Result Review")]
    public static void OpenReviewScene()
    {
        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            EditorSceneManager.OpenScene(ScenePath);
    }
}
