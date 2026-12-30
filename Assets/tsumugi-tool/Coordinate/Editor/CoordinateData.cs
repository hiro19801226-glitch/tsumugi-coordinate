using System;
using System.Collections.Generic;
using UnityEngine;

namespace TsumugiTool.Coordinate
{
    /// <summary>
    /// コーデデータの保存先。アバターごとに1ファイル作成する想定。
    /// </summary>
    public class CoordinateData : ScriptableObject
    {
        public List<CoordinateEntry> entries = new List<CoordinateEntry>();
    }

    /// <summary>保存された1つのコーデ。</summary>
    [Serializable]
    public class CoordinateEntry
    {
        public string name = "新しいコーデ";
        public List<ObjectState> objectStates = new List<ObjectState>();
        public List<BlendShapeState> blendShapeStates = new List<BlendShapeState>();

        public CoordinateEntry Clone()
        {
            var clone = new CoordinateEntry { name = name + " のコピー" };
            foreach (var state in objectStates)
            {
                clone.objectStates.Add(new ObjectState
                {
                    path = state.path,
                    active = state.active
                });
            }
            foreach (var state in blendShapeStates)
            {
                clone.blendShapeStates.Add(new BlendShapeState
                {
                    rendererPath = state.rendererPath,
                    blendShapeName = state.blendShapeName,
                    weight = state.weight
                });
            }
            return clone;
        }
    }

    /// <summary>オブジェクト1つの表示状態。path はアバタールートからの相対パス。</summary>
    [Serializable]
    public class ObjectState
    {
        public string path;
        public bool active;
    }

    /// <summary>シェイプキー1つの値。</summary>
    [Serializable]
    public class BlendShapeState
    {
        public string rendererPath;
        public string blendShapeName;
        public float weight;
    }
}
