using System.IO;
using UnityEditor;
using UnityEngine;

namespace TsumugiTool.Coordinate
{
    /// <summary>コーデ帳のメイン画面。</summary>
    public class CoordinateWindow : EditorWindow
    {
        private const string DataFolder = "Assets/tsumugi-tool/Coordinate/Data";

        private enum EntryAction { None, Apply, Overwrite, Duplicate, Delete }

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

            if (_root == null)
            {
                EditorGUILayout.HelpBox(
                    "アバタールートが未指定です。Hierarchyからアバターの一番上のオブジェクトを" +
                    "「アバタールート」欄にドラッグ＆ドロップしてください。",
                    MessageType.Info);
            }
            if (_data == null)
            {
                EditorGUILayout.HelpBox(
                    "コーデデータが未指定です。「コーデデータを新規作成」を押すか、" +
                    "作成済みのコーデデータを指定してください。",
                    MessageType.Info);
                return;
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("コーデ一覧", EditorStyles.boldLabel);

            if (_data.entries.Count == 0)
            {
                EditorGUILayout.HelpBox(
                    "まだコーデがありません。衣装の表示状態やシェイプキーを整えてから、" +
                    "「現在の状態をコーデとして保存」を押してください。",
                    MessageType.Info);
                return;
            }

            var action = EntryAction.None;
            var actionIndex = -1;
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            for (var i = 0; i < _data.entries.Count; i++)
            {
                var clicked = DrawEntry(i);
                if (clicked == EntryAction.None) continue;
                action = clicked;
                actionIndex = i;
            }
            EditorGUILayout.EndScrollView();

            if (action == EntryAction.None) return;

            // 確認ダイアログの表示や一覧の増減はGUIレイアウトの途中で行わず、
            // 一覧を描き終えてから実行して、このOnGUIの残りの処理を打ち切る。
            RunAction(action, actionIndex);
            GUIUtility.ExitGUI();
        }

        /// <summary>一覧の1行を描画し、押されたボタンに対応する操作を返す。</summary>
        private EntryAction DrawEntry(int index)
        {
            var action = EntryAction.None;
            var entry = _data.entries[index];
            EditorGUILayout.BeginHorizontal();

            var newName = EditorGUILayout.TextField(entry.name);
            if (newName != entry.name)
            {
                Undo.RecordObject(_data, "コーデ名を変更");
                entry.name = newName;
                EditorUtility.SetDirty(_data);
            }

            using (new EditorGUI.DisabledScope(_root == null))
            {
                if (GUILayout.Button("適用", GUILayout.Width(52))) action = EntryAction.Apply;
                if (GUILayout.Button("上書き", GUILayout.Width(52))) action = EntryAction.Overwrite;
            }
            if (GUILayout.Button("複製", GUILayout.Width(52))) action = EntryAction.Duplicate;
            if (GUILayout.Button("削除", GUILayout.Width(52))) action = EntryAction.Delete;

            EditorGUILayout.EndHorizontal();
            return action;
        }

        private void RunAction(EntryAction action, int index)
        {
            var entry = _data.entries[index];
            switch (action)
            {
                case EntryAction.Apply:
                    CoordinateApplier.Apply(_root, entry);
                    break;

                case EntryAction.Overwrite:
                    if (!EditorUtility.DisplayDialog(
                            "上書き保存",
                            $"「{entry.name}」を現在の状態で上書きしますか？",
                            "上書き", "キャンセル")) return;
                    Undo.RecordObject(_data, "コーデを上書き");
                    _data.entries[index] = CoordinateRecorder.Record(_root, entry.name);
                    SaveData();
                    break;

                case EntryAction.Duplicate:
                    EndNameEditing();
                    Undo.RecordObject(_data, "コーデを複製");
                    _data.entries.Insert(index + 1, entry.Clone());
                    SaveData();
                    break;

                case EntryAction.Delete:
                    if (!EditorUtility.DisplayDialog(
                            "削除",
                            $"「{entry.name}」を削除しますか？",
                            "削除", "キャンセル")) return;
                    EndNameEditing();
                    Undo.RecordObject(_data, "コーデを削除");
                    _data.entries.RemoveAt(index);
                    SaveData();
                    break;
            }
        }

        /// <summary>
        /// 名前欄の編集を終える。編集中のまま行がずれると、別のコーデの欄に
        /// 編集中の名前が残り、続けて入力したときにそのコーデの名前を書き換えてしまう。
        /// </summary>
        private static void EndNameEditing()
        {
            GUI.FocusControl(null);
        }

        private void SaveEntry(string entryName)
        {
            Undo.RecordObject(_data, "コーデを保存");
            _data.entries.Add(CoordinateRecorder.Record(_root, entryName));
            SaveData();
        }

        private void SaveData()
        {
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
