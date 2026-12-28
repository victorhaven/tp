using System;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine.AddressableAssets;

namespace UnityWorld.Resources
{
    [Serializable]
    public sealed class AssetReferenceScene : AssetReference
    {
        public AssetReferenceScene(string guid)
            : base(guid)
        {
        }

#if UNITY_EDITOR
        public override bool ValidateAsset(UnityEngine.Object obj)
        {
            return obj is SceneAsset;
        }

        public override bool ValidateAsset(string path)
        {
            return AssetDatabase.GetMainAssetTypeAtPath(path) == typeof(SceneAsset);
        }
#endif
    }
}
