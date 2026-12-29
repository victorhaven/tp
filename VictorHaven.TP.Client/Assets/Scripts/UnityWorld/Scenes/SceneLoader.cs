using System;
using UnityEngine;
using UnityWorld.Bootstrap;

namespace UnityWorld.Scenes
{
    public abstract class SceneLoader : MonoBehaviour, IDisposable
    {
        public abstract void Initialize(SessionContext sessionContext);
        public abstract void Dispose();
    }
}
