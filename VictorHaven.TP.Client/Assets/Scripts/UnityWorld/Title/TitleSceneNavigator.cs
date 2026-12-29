using System;
using System.Threading.Tasks;
using Core.Title;
using UnityWorld.Bootstrap;
using UnityWorld.Resources;

namespace UnityWorld.Title
{
    public sealed class TitleSceneNavigator : ITitleSceneNavigator
    {
        private readonly SessionContext _sessionContext;
        private readonly AssetReferenceScene _titleScene;

        public TitleSceneNavigator(SessionContext sessionContext, AssetReferenceScene titleScene)
        {
            _sessionContext = sessionContext ?? throw new ArgumentNullException(nameof(sessionContext));
            if (titleScene == null || !titleScene.RuntimeKeyIsValid())
            {
                throw new ArgumentException("Title scene reference must be valid.", nameof(titleScene));
            }

            _titleScene = titleScene;
        }

        public async Task<bool> TryNavigateToTitleAsync()
        {
            if (_sessionContext.SessionCancellationToken.IsCancellationRequested
                || _sessionContext.SceneTransitioner.IsDisposed
                || _sessionContext.SceneTransitioner.IsTransitioning)
            {
                return false;
            }

            await _sessionContext.SceneTransitioner.TransitionToAsync(
                _titleScene,
                _sessionContext,
                _sessionContext.SessionCancellationToken);
            return true;
        }
    }
}
