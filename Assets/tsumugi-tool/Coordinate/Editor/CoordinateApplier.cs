using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace TsumugiTool.Coordinate
{
    /// <summary>保存されたコーデをアバターに適用する。Undo対応。</summary>
    public static class CoordinateApplier
    {
        public static void Apply(GameObject root, CoordinateEntry entry)
        {
            var missing = new List<string>();
            var changed = new HashSet<Object>();

            // 直前の操作と同じUndoグループに混ざらないように、新しいグループで始める
            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();

            // 同じパスが複数記録されている場合は、Findで見つかる最初の1つの値だけを使う
            var appliedPaths = new HashSet<string>();
            foreach (var state in entry.objectStates)
            {
                if (!appliedPaths.Add(state.path)) continue;
                var target = root.transform.Find(state.path);
                if (target == null)
                {
                    missing.Add(state.path);
                    continue;
                }
                if (target.gameObject.activeSelf == state.active) continue;
                RecordUndo(target.gameObject, changed);
                target.gameObject.SetActive(state.active);
            }

            var appliedShapes = new HashSet<(string, string)>();
            foreach (var state in entry.blendShapeStates)
            {
                if (!appliedShapes.Add((state.rendererPath, state.blendShapeName))) continue;
                var target = root.transform.Find(state.rendererPath);
                var renderer = target != null
                    ? target.GetComponent<SkinnedMeshRenderer>()
                    : null;
                if (renderer == null || renderer.sharedMesh == null)
                {
                    missing.Add(state.rendererPath);
                    continue;
                }
                var index = renderer.sharedMesh.GetBlendShapeIndex(state.blendShapeName);
                if (index < 0)
                {
                    missing.Add($"{state.rendererPath}（シェイプキー: {state.blendShapeName}）");
                    continue;
                }
                if (Mathf.Approximately(renderer.GetBlendShapeWeight(index), state.weight))
                    continue;
                RecordUndo(renderer, changed);
                renderer.SetBlendShapeWeight(index, state.weight);
            }

            if (changed.Count > 0)
            {
                // Undo.RecordObject だけでは、Prefabインスタンスのシェイプキー値が
                // オーバーライドに記録されず、シーンを開き直すと失われることがある。
                // Undoの差分が確定する前（CollapseUndoOperations より前）に呼ぶ必要がある。
                foreach (var target in changed)
                {
                    EditorUtility.SetDirty(target);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(target);
                }
                Undo.SetCurrentGroupName("コーデを適用: " + entry.name);
                Undo.CollapseUndoOperations(group);
            }

            if (missing.Count > 0)
            {
                Debug.LogWarning(
                    "[つむぎコーデ帳] 次のオブジェクトまたはシェイプキーが見つかりませんでした" +
                    "（名前変更などでパスが変わった可能性があります）:\n" +
                    string.Join("\n", missing.Distinct()));
            }
        }

        private static void RecordUndo(Object target, HashSet<Object> changed)
        {
            if (changed.Add(target)) Undo.RecordObject(target, "コーデを適用");
        }
    }
}
