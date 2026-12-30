using System.Collections.Generic;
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
            Undo.SetCurrentGroupName("コーデを適用: " + entry.name);
            var group = Undo.GetCurrentGroup();

            foreach (var state in entry.objectStates)
            {
                var target = root.transform.Find(state.path);
                if (target == null)
                {
                    missing.Add(state.path);
                    continue;
                }
                if (target.gameObject.activeSelf == state.active) continue;
                Undo.RecordObject(target.gameObject, "コーデを適用");
                target.gameObject.SetActive(state.active);
                EditorUtility.SetDirty(target.gameObject);
            }

            foreach (var state in entry.blendShapeStates)
            {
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
                if (index < 0) continue;
                if (Mathf.Approximately(renderer.GetBlendShapeWeight(index), state.weight))
                    continue;
                Undo.RecordObject(renderer, "コーデを適用");
                renderer.SetBlendShapeWeight(index, state.weight);
                EditorUtility.SetDirty(renderer);
            }

            Undo.CollapseUndoOperations(group);

            if (missing.Count > 0)
            {
                Debug.LogWarning(
                    "[つむぎコーデ帳] 次のオブジェクトが見つかりませんでした" +
                    "（名前変更などでパスが変わった可能性があります）:\n" +
                    string.Join("\n", missing));
            }
        }
    }
}
