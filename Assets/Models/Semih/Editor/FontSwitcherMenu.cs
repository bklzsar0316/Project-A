using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Yazi tipi secim menusu. Ctrl+Z ile geri alinabilir, sahneyi kaydetmez.</summary>
public static class FontSwitcherMenu
{
    private const string Chakra = "Chakra Petch";
    private const string Lexend = "Lexend";

    [MenuItem("Semih/Yazı tipi/Chakra Petch")]
    private static void UseChakra()
    {
        Switch(Chakra);
    }

    [MenuItem("Semih/Yazı tipi/Lexend")]
    private static void UseLexend()
    {
        Switch(Lexend);
    }

    [MenuItem("Semih/Yazı tipi/Eski yazı tipi")]
    private static void UseOld()
    {
        Switch(null);
    }

    [MenuItem("Semih/Yazı tipi/Chakra Petch", true)]
    [MenuItem("Semih/Yazı tipi/Lexend", true)]
    [MenuItem("Semih/Yazı tipi/Eski yazı tipi", true)]
    private static bool CanSwitch()
    {
        return !Application.isPlaying;
    }

    private static void Switch(string style)
    {
        var switcher = Object.FindAnyObjectByType<FontSwitcher>(FindObjectsInactive.Include);
        if (switcher == null)
        {
            EditorUtility.DisplayDialog("Yazı tipi", "Bu sahnede FontSwitcher yok.", "Tamam");
            return;
        }

        var targets = new List<Object>();
        foreach (FontSwitcher.Entry entry in switcher.Entries)
        {
            if (entry.text != null) targets.Add(entry.text);
        }

        Undo.RecordObjects(targets.ToArray(), "Yazı tipi");
        if (style == null) switcher.ApplyOld();
        else if (!switcher.ApplyStyle(style)) Debug.LogWarning("[FontSwitcher] Stil yok: " + style, switcher);

        foreach (Object target in targets)
        {
            EditorUtility.SetDirty(target);
            PrefabUtility.RecordPrefabInstancePropertyModifications(target);
        }
        EditorSceneManager.MarkSceneDirty(switcher.gameObject.scene);
    }
}
