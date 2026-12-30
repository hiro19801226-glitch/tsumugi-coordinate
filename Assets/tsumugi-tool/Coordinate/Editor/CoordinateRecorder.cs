using UnityEditor;
using UnityEngine;

namespace TsumugiTool.Coordinate
{
    /// <summary>アバターの現在の状態をコーデとして記録する。</summary>
    public static class CoordinateRecorder
    {
        public static CoordinateEntry Record(GameObject root, string entryName)
        {
            var entry = new CoordinateEntry { name = entryName };

            // 表示状態（ルート自身は除く）
            foreach (var transform in root.GetComponentsInChildren<Transform>(true))
            {
                if (transform == root.transform) continue;
                entry.objectStates.Add(new ObjectState
                {
                    path = AnimationUtility.CalculateTransformPath(transform, root.transform),
                    active = transform.gameObject.activeSelf
                });
            }

            // シェイプキー値
            foreach (var renderer in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var mesh = renderer.sharedMesh;
                if (mesh == null) continue;
                var rendererPath =
                    AnimationUtility.CalculateTransformPath(renderer.transform, root.transform);
                for (var i = 0; i < mesh.blendShapeCount; i++)
                {
                    entry.blendShapeStates.Add(new BlendShapeState
                    {
                        rendererPath = rendererPath,
                        blendShapeName = mesh.GetBlendShapeName(i),
                        weight = renderer.GetBlendShapeWeight(i)
                    });
                }
            }

            return entry;
        }
    }
}
