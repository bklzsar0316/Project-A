using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Zemin ve duvar dokulari icin eski/yeni gecis menusu. Ctrl+Z ile geri alinabilir, sahneyi kaydetmez.</summary>
public static class SurfaceTextureMenu
{
    [MenuItem("Semih/Dokular/Yeni zemin ve duvar")]
    private static void UseNew()
    {
        Switch(true);
    }

    [MenuItem("Semih/Dokular/Eski zemin ve duvar")]
    private static void UseOld()
    {
        Switch(false);
    }

    [MenuItem("Semih/Dokular/Yeni zemin ve duvar", true)]
    [MenuItem("Semih/Dokular/Eski zemin ve duvar", true)]
    private static bool CanSwitch()
    {
        return !Application.isPlaying;
    }

    private static void Switch(bool useNew)
    {
        var switcher = Object.FindAnyObjectByType<SurfaceTextureSwitcher>(FindObjectsInactive.Include);
        if (switcher == null)
        {
            EditorUtility.DisplayDialog("Dokular", "Bu sahnede SurfaceTextureSwitcher yok.", "Tamam");
            return;
        }

        var targets = new List<Object>();
        foreach (SurfaceTextureSwitcher.Surface surface in switcher.Surfaces)
        {
            if (surface.filter != null) targets.Add(surface.filter);
            if (surface.renderer != null) targets.Add(surface.renderer);
        }

        Undo.RecordObjects(targets.ToArray(), useNew ? "Yeni dokular" : "Eski dokular");
        switcher.Apply(useNew);
        foreach (Object target in targets) PrefabUtility.RecordPrefabInstancePropertyModifications(target);
        EditorSceneManager.MarkSceneDirty(switcher.gameObject.scene);
    }
}
