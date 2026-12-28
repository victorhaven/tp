using UnityEngine;
using UnityWorld.Bootstrap;

namespace UnityWorld.Scenes
{
    public abstract class SceneLoader : MonoBehaviour
    {
        public abstract void Initialize(SessionContext sessionContext);
    }
}
