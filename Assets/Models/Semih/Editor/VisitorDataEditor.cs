using UnityEditor;
using UnityEngine;

/// <summary>
/// Ziyaretci dosyasinin Inspector ekrani. Yazilari Turkce basliklarla ve oyunda ciktiklari sirayla gosterir.
/// Yalnizca gorunumu degistirir, veri ayni alanlarda durur.
/// </summary>
[CustomEditor(typeof(SO_VisitorData))]
public class VisitorDataEditor : Editor
{
    private static bool _showOther;
    private GUIStyle _area;

    public override void OnInspectorGUI()
    {
        if (_area == null) _area = new GUIStyle(EditorStyles.textArea) { wordWrap = true, fontSize = 13 };

        serializedObject.Update();

        EditorGUILayout.PropertyField(Find("patientName"), new GUIContent("İsim"));

        Header("PENCEREDE SÖYLEDİKLERİ (sırayla)");
        DrawLines(Find("examinationDialogues"));

        Header("SONRA SÖYLEDİKLERİ");
        Text("repeatLine", "Tekrar konuşunca");
        SerializedProperty type = Find("requestType");
        bool wantsProduct = type.intValue == (int)VisitorRequestType.Product;
        if (wantsProduct)
        {
            Text("waitingLine", "Ürünü beklerken konuşunca");
            Text("wrongProductLine", "Yanlış ürün verince");
        }
        else
        {
            Header("CEVAP SEÇENEKLERİ (Yardım Et deyince çıkar)");
            DrawReplyOptions(Find("replyOptions"));
        }
        Text("helpResponse", "Yardım edince");
        Text("rejectResponse", "Geri çevrilince");

        Header("BİLGİSAYARDA YAZANLAR (kişi bunları söylemez)");
        Text("requestSummary", "Talep");
        Text("registryNote", "Kayıt notu");

        Header("AYARLAR");
        type.intValue = EditorGUILayout.Popup("Ne istiyor", type.intValue, new[] { "Dert anlatmak", "Ürün", "Teknik yardım" });
        if (wantsProduct) EditorGUILayout.PropertyField(Find("requestedProduct"), new GUIContent("İstediği ürün"));
        SerializedProperty decision = Find("correctDecision");
        decision.intValue = EditorGUILayout.Popup("Doğru karar", decision.intValue, new[] { "Yardım et", "Geri çevir" });
        EditorGUILayout.PropertyField(Find("temperature"), new GUIContent("Ateş"));
        EditorGUILayout.PropertyField(Find("baseBPM"), new GUIContent("Nabız"));

        serializedObject.ApplyModifiedProperties();

        EditorGUILayout.Space(10);
        using (new EditorGUI.DisabledScope(!EditorUtility.IsDirty(target)))
        {
            if (GUILayout.Button(EditorUtility.IsDirty(target) ? "KAYDET" : "Kaydedildi", GUILayout.Height(30)))
            {
                AssetDatabase.SaveAssetIfDirty(target);
            }
        }

        EditorGUILayout.Space(10);
        _showOther = EditorGUILayout.Foldout(_showOther, "Diğer bütün alanlar", true);
        if (_showOther) DrawDefaultInspector();
    }

    private void DrawLines(SerializedProperty lines)
    {
        int remove = -1;
        for (int i = 0; i < lines.arraySize; i++)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField((i + 1) + ". cümle");
                if (GUILayout.Button("Sil", GUILayout.Width(45))) remove = i;
            }

            Area(lines.GetArrayElementAtIndex(i));
        }

        if (remove >= 0) lines.DeleteArrayElementAtIndex(remove);
        if (GUILayout.Button("Cümle ekle"))
        {
            lines.arraySize++;
            lines.GetArrayElementAtIndex(lines.arraySize - 1).stringValue = "";
        }
    }

    private void DrawReplyOptions(SerializedProperty options)
    {
        int remove = -1;
        for (int i = 0; i < options.arraySize; i++)
        {
            SerializedProperty item = options.GetArrayElementAtIndex(i);
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField((i + 1) + ". cevap", EditorStyles.boldLabel);
                    SerializedProperty isCorrect = item.FindPropertyRelative("isCorrect");
                    isCorrect.boolValue = EditorGUILayout.ToggleLeft("Doğru cevap", isCorrect.boolValue, GUILayout.Width(110));
                    if (GUILayout.Button("Sil", GUILayout.Width(45))) remove = i;
                }

                EditorGUILayout.LabelField("Cevap metni");
                Area(item.FindPropertyRelative("text"));
                EditorGUILayout.LabelField("Ziyaretçinin tepkisi");
                Area(item.FindPropertyRelative("response"));
            }
        }

        if (remove >= 0) options.DeleteArrayElementAtIndex(remove);
        if (GUILayout.Button("Cevap ekle"))
        {
            int newIndex = options.arraySize;
            options.arraySize++;
            SerializedProperty added = options.GetArrayElementAtIndex(newIndex);
            added.FindPropertyRelative("text").stringValue = "";
            added.FindPropertyRelative("isCorrect").boolValue = false;
            added.FindPropertyRelative("response").stringValue = "";
        }
    }

    private void Text(string field, string label)
    {
        EditorGUILayout.LabelField(label);
        Area(Find(field));
    }

    private void Area(SerializedProperty property)
    {
        EditorGUI.BeginChangeCheck();
        string value = EditorGUILayout.TextArea(property.stringValue, _area, GUILayout.MinHeight(36));
        if (EditorGUI.EndChangeCheck()) property.stringValue = value;
    }

    private static void Header(string title)
    {
        EditorGUILayout.Space(12);
        EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
    }

    private SerializedProperty Find(string field)
    {
        return serializedObject.FindProperty(field);
    }
}
