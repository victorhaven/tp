using System;
using System.Threading.Tasks;
using Core.Home;
using UnityWorld.Bootstrap;
using UnityWorld.Resources;

namespace UnityWorld.Home
{
    public sealed class HomeSceneNavigator : IHomeSceneNavigator
    {
        private readonly SessionContext _sessionContext;
        private readonly AssetReferenceScene _homeScene;

        public HomeSceneNavigator(SessionContext sessionContext, AssetReferenceScene homeScene)
        {
            _sessionContext = sessionContext ?? throw new ArgumentNullException(nameof(sessionContext));
            if (homeScene == null || !homeScene.RuntimeKeyIsValid())
            {
                throw new ArgumentException("Home scene reference must be valid.", nameof(homeScene));
            }

            _homeScene = homeScene;
        }

        public async Task<bool> TryNavigateToHomeAsync()
        {
            if (_sessionContext.SessionCancellationToken.IsCancellationRequested
                || _sessionContext.SceneTransitioner.IsDisposed
                || _sessionContext.SceneTransitioner.IsTransitioning)
            {
                return false;
            }

            await _sessionContext.SceneTransitioner.TransitionToAsync(
                _homeScene,
                _sessionContext,
                _sessionContext.SessionCancellationToken);
            return true;
        }
    }
}
