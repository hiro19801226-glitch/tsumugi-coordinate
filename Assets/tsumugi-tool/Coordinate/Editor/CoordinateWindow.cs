using System.IO;
using UnityEditor;
using UnityEngine;

namespace TsumugiTool.Coordinate
{
    /// <summary>コーデ帳のメイン画面。</summary>
    public class CoordinateWindow : EditorWindow
    {
        private const string DataFolder = "Assets/tsumugi-tool/Coordinate/Data";

        private GameObject _root;
        private CoordinateData _data;
        private string _newEntryName = "新しいコーデ";
        private Vector2 _scroll;

        [MenuItem("Tools/tsumugi-tool/コーデ帳")]
        public static void Open()
        {
            GetWindow<CoordinateWindow>("コーデ帳");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("つむぎコーデ帳", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            _root = (GameObject)EditorGUILayout.ObjectField(
                "アバタールート", _root, typeof(GameObject), true);
            _data = (CoordinateData)EditorGUILayout.ObjectField(
                "コーデデータ", _data, typeof(CoordinateData), false);

            if (_data == null && GUILayout.Button("コーデデータを新規作成"))
            {
                _data = CreateDataAsset();
            }

            EditorGUILayout.Space();

            using (new EditorGUI.DisabledScope(_root == null || _data == null))
            {
                _newEntryName = EditorGUILayout.TextField("コーデ名", _newEntryName);
                if (GUILayout.Button("現在の状態をコーデとして保存"))
                {
                    SaveEntry(_newEntryName);
                }
            }

            if (_root == null || _data == null)
            {
                EditorGUILayout.HelpBox(
                    "アバタールートとコーデデータを指定してください。",
                    MessageType.Info);
                return;
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("コーデ一覧", EditorStyles.boldLabel);

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            for (var i = 0; i < _data.entries.Count; i++)
            {
                DrawEntry(i);
            }
            EditorGUILayout.EndScrollView();
        }

        private void DrawEntry(int index)
        {
            var entry = _data.entries[index];
            EditorGUILayout.BeginHorizontal();

            var newName = EditorGUILayout.TextField(entry.name);
            if (newName != entry.name)
            {
                Undo.RecordObject(_data, "コーデ名を変更");
                entry.name = newName;
                EditorUtility.SetDirty(_data);
            }

            if (GUILayout.Button("適用", GUILayout.Width(52)))
            {
                CoordinateApplier.Apply(_root, entry);
            }
            if (GUILayout.Button("上書き", GUILayout.Width(52)))
            {
                if (EditorUtility.DisplayDialog(
                        "上書き保存",
                        $"「{entry.name}」を現在の状態で上書きしますか？",
                        "上書き", "キャンセル"))
                {
                    Undo.RecordObject(_data, "コーデを上書き");
                    var recorded = CoordinateRecorder.Record(_root, entry.name);
                    _data.entries[index] = recorded;
                    EditorUtility.SetDirty(_data);
                    AssetDatabase.SaveAssets();
                }
            }
            if (GUILayout.Button("複製", GUILayout.Width(52)))
            {
                Undo.RecordObject(_data, "コーデを複製");
                _data.entries.Insert(index + 1, entry.Clone());
                EditorUtility.SetDirty(_data);
                AssetDatabase.SaveAssets();
            }
            if (GUILayout.Button("削除", GUILayout.Width(52)))
            {
                if (EditorUtility.DisplayDialog(
                        "削除",
                        $"「{entry.name}」を削除しますか？",
                        "削除", "キャンセル"))
                {
                    Undo.RecordObject(_data, "コーデを削除");
                    _data.entries.RemoveAt(index);
                    EditorUtility.SetDirty(_data);
                    AssetDatabase.SaveAssets();
                    GUIUtility.ExitGUI();
                }
            }

            EditorGUILayout.EndHorizontal();
        }

        private void SaveEntry(string entryName)
        {
            Undo.RecordObject(_data, "コーデを保存");
            _data.entries.Add(CoordinateRecorder.Record(_root, entryName));
            EditorUtility.SetDirty(_data);
            AssetDatabase.SaveAssets();
        }

        private static CoordinateData CreateDataAsset()
        {
            if (!AssetDatabase.IsValidFolder(DataFolder))
            {
                Directory.CreateDirectory(DataFolder);
                AssetDatabase.Refresh();
            }
            var path = AssetDatabase.GenerateUniqueAssetPath(
                DataFolder + "/CoordinateData.asset");
            var data = CreateInstance<CoordinateData>();
            AssetDatabase.CreateAsset(data, path);
            AssetDatabase.SaveAssets();
            return data;
        }
    }
}
