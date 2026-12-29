using System;
using UnityWorld.Bootstrap;
using UnityWorld.Scenes;

namespace UnityWorld.Home
{
    public sealed class HomeSceneLoader : SceneLoader
    {
        private bool _isInitialized;
        private bool _isDisposed;

        public override void Initialize(SessionContext sessionContext)
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(nameof(HomeSceneLoader));
            }

            if (_isInitialized)
            {
                throw new InvalidOperationException("HomeSceneLoader has already been initialized.");
            }

            if (sessionContext == null)
            {
                throw new ArgumentNullException(nameof(sessionContext));
            }

            _isInitialized = true;
        }

        public override void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
        }

        private void OnDestroy()
        {
            Dispose();
        }
    }
}
