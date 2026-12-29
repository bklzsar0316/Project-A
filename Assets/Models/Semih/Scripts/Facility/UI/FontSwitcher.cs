using System;
using TMPro;
using UnityEngine;

/// <summary>
/// Sahnedeki yazilarin ilk fontunu ve secilebilir yeni fontlari saklar; aralarinda gecis yapar.
/// Editorde: ust menu > Semih > Yazi tipi. Yazi renklerine ve boyutlarina dokunmaz.
/// </summary>
public class FontSwitcher : MonoBehaviour
{
    [Serializable]
    public class Style
    {
        public string name;
        public TMP_FontAsset regular;
        public TMP_FontAsset bold;
        public Material outline;
        [Tooltip("Kutusuz ekran yazilari: siyah kenarlikli malzemeler.")]
        public Material hudRegular;
        public Material hudBold;
    }

    [Serializable]
    public class Entry
    {
        public TMP_Text text;
        public bool bold;
        public bool outline;
        public bool hud;
        public TMP_FontAsset oldFont;
        public Material oldMaterial;
    }

    [SerializeField] private Style[] styles = Array.Empty<Style>();
    [SerializeField] private Entry[] entries = Array.Empty<Entry>();

    public Style[] Styles
    {
        get => styles;
        set => styles = value;
    }

    public Entry[] Entries
    {
        get => entries;
        set => entries = value;
    }

    /// <summary>Stil bulunamazsa false doner ve hicbir seyi degistirmez.</summary>
    public bool ApplyStyle(string styleName)
    {
        Style style = Array.Find(styles, s => s.name == styleName);
        if (style == null) return false;

        foreach (Entry entry in entries)
        {
            if (entry.text == null) continue;
            TMP_FontAsset font = entry.bold ? style.bold : style.regular;
            entry.text.font = font;
            Material hudMaterial = entry.bold ? style.hudBold : style.hudRegular;
            if (entry.hud && hudMaterial != null) entry.text.fontSharedMaterial = hudMaterial;
            else entry.text.fontSharedMaterial = entry.outline ? style.outline : font.material;
        }
        return true;
    }

    public void ApplyOld()
    {
        foreach (Entry entry in entries)
        {
            if (entry.text == null) continue;
            entry.text.font = entry.oldFont;
            entry.text.fontSharedMaterial = entry.oldMaterial;
        }
    }
}
