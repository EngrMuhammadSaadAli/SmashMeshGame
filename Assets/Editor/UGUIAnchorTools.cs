using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Editor helpers for converting uGUI RectTransform offsets into proportional anchors.
/// </summary>
public static class UGUIAnchorTools
{
    [MenuItem("uGUI/Anchors to Corners %#[")]
    private static void AnchorsToCorners()
    {
        RectTransform selected = Selection.activeTransform as RectTransform;
        if (!ConvertToCorners(selected))
            return;

        EditorSceneManager.MarkSceneDirty(selected.gameObject.scene);
    }

    [MenuItem("uGUI/Anchors to Corners (All UI in Active Scene)")]
    private static void AnchorsToCornersForActiveScene()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.isLoaded)
            return;

        var transforms = new List<RectTransform>();
        foreach (GameObject root in scene.GetRootGameObjects())
            transforms.AddRange(root.GetComponentsInChildren<RectTransform>(true));

        Undo.RecordObjects(transforms.ToArray(), "Set UI Anchors to Corners");

        int converted = 0;
        foreach (RectTransform rectTransform in transforms)
        {
            if (ConvertToCorners(rectTransform, recordUndo: false))
                converted++;
        }

        if (converted > 0)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log($"Set anchors to corners on {converted} UI elements in '{scene.name}'.");
        }
    }

    private static bool ConvertToCorners(RectTransform rectTransform, bool recordUndo = true)
    {
        if (rectTransform == null || !(rectTransform.parent is RectTransform parent))
            return false;

        Vector2 parentSize = parent.rect.size;
        if (parentSize.x <= Mathf.Epsilon || parentSize.y <= Mathf.Epsilon)
        {
            Debug.LogWarning($"Skipped '{rectTransform.name}': parent RectTransform has zero size.", rectTransform);
            return false;
        }

        if (recordUndo)
            Undo.RecordObject(rectTransform, "Set UI Anchors to Corners");

        Vector2 newAnchorMin = rectTransform.anchorMin +
                               Vector2.Scale(rectTransform.offsetMin, new Vector2(1f / parentSize.x, 1f / parentSize.y));
        Vector2 newAnchorMax = rectTransform.anchorMax +
                               Vector2.Scale(rectTransform.offsetMax, new Vector2(1f / parentSize.x, 1f / parentSize.y));

        rectTransform.anchorMin = newAnchorMin;
        rectTransform.anchorMax = newAnchorMax;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;

        PrefabUtility.RecordPrefabInstancePropertyModifications(rectTransform);
        return true;
    }
}
