using System;
using System.Threading;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using UnityWorld.Bootstrap;
using UnityWorld.Resources;

namespace UnityWorld.Scenes
{
    public sealed class SceneTransitioner : IDisposable
    {
        private readonly TransitionCoverView _transitionCover;
        private readonly Camera _fallbackCamera;
        private readonly Scene _hostScene;
        private AsyncOperationHandle<SceneInstance> _activeSceneHandle;
        private SceneLoader _activeSceneLoader;
        private bool _hasActiveScene;
        private bool _isTransitioning;
        private bool _isDisposed;

        public bool IsTransitioning => _isTransitioning;
        public bool IsDisposed => _isDisposed;

        public SceneTransitioner(TransitionCoverView transitionCover, Camera fallbackCamera, Scene hostScene)
        {
            if (transitionCover == null)
            {
                throw new ArgumentNullException(nameof(transitionCover));
            }

            if (fallbackCamera == null)
            {
                throw new ArgumentNullException(nameof(fallbackCamera));
            }

            if (!hostScene.IsValid() || !hostScene.isLoaded)
            {
                throw new ArgumentException("Host scene must be valid and loaded.", nameof(hostScene));
            }

            _transitionCover = transitionCover;
            _fallbackCamera = fallbackCamera;
            _hostScene = hostScene;
        }

        public async Awaitable TransitionToAsync(
            AssetReferenceScene targetScene,
            SessionContext sessionContext,
            CancellationToken cancellationToken)
        {
            ThrowIfDisposed();

            if (targetScene == null)
            {
                throw new ArgumentNullException(nameof(targetScene));
            }

            if (sessionContext == null)
            {
                throw new ArgumentNullException(nameof(sessionContext));
            }

            if (_isTransitioning)
            {
                throw new InvalidOperationException("A scene transition is already in progress.");
            }

            _isTransitioning = true;
            try
            {
                _transitionCover.Show();
                _fallbackCamera.enabled = true;

                if (_hasActiveScene)
                {
                    await UnloadActiveSceneAndFlushResourcesAsync(cancellationToken);
                }

                cancellationToken.ThrowIfCancellationRequested();
                ThrowIfDisposed();

                AsyncOperationHandle<SceneInstance> loadHandle = Addressables.LoadSceneAsync(
                    targetScene,
                    LoadSceneMode.Additive,
                    activateOnLoad: true);
                SceneInstance sceneInstance = await loadHandle.Task;

                if (loadHandle.Status != AsyncOperationStatus.Succeeded)
                {
                    Exception failure = loadHandle.OperationException;
                    if (loadHandle.IsValid())
                    {
                        Addressables.Release(loadHandle);
                    }

                    throw new InvalidOperationException($"Failed to load scene '{targetScene.AssetGUID}'.", failure);
                }

                if (cancellationToken.IsCancellationRequested || _isDisposed)
                {
                    await UnloadSceneHandleAsync(loadHandle);
                    await UnityEngine.Resources.UnloadUnusedAssets();
                    cancellationToken.ThrowIfCancellationRequested();
                    ThrowIfDisposed();
                }

                _activeSceneHandle = loadHandle;
                _hasActiveScene = true;
                SceneManager.SetActiveScene(sceneInstance.Scene);

                SceneLoader sceneLoader = FindSceneLoader(sceneInstance.Scene);
                _activeSceneLoader = sceneLoader;
                sceneLoader.Initialize(sessionContext);

                _fallbackCamera.enabled = false;
                await Awaitable.NextFrameAsync(cancellationToken);
                ThrowIfDisposed();
                _transitionCover.Hide();
            }
            finally
            {
                _isTransitioning = false;
            }
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            DisposeActiveSceneLoader();

            if (!_hasActiveScene)
            {
                return;
            }

            AsyncOperationHandle<SceneInstance> outgoingHandle = _activeSceneHandle;
            _activeSceneHandle = default;
            _hasActiveScene = false;
            RestoreHostActiveScene();
            if (outgoingHandle.IsValid())
            {
                Addressables.Release(outgoingHandle);
            }
        }

        private async Awaitable UnloadActiveSceneAndFlushResourcesAsync(CancellationToken cancellationToken)
        {
            DisposeActiveSceneLoader();
            RestoreHostActiveScene();

            AsyncOperationHandle<SceneInstance> outgoingHandle = _activeSceneHandle;
            _activeSceneHandle = default;
            _hasActiveScene = false;

            await UnloadSceneHandleAsync(outgoingHandle);
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            // Why: Wait one frame so Unity finalizes destroyed scene objects and UI Toolkit panels before UnloadUnusedAssets sweeps them.
            await Awaitable.NextFrameAsync(cancellationToken);

            // Why: Additive Addressables scene unloads do not invoke UnloadUnusedAssets automatically.
            await UnityEngine.Resources.UnloadUnusedAssets();
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();
        }

        private void ThrowIfDisposed()
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(nameof(SceneTransitioner));
            }
        }

        private void DisposeActiveSceneLoader()
        {
            SceneLoader outgoingLoader = _activeSceneLoader;
            _activeSceneLoader = null;
            outgoingLoader?.Dispose();
        }

        private void RestoreHostActiveScene()
        {
            if (_hostScene.IsValid() && _hostScene.isLoaded)
            {
                SceneManager.SetActiveScene(_hostScene);
            }
        }

        private static async Awaitable UnloadSceneHandleAsync(AsyncOperationHandle<SceneInstance> sceneHandle)
        {
            AsyncOperationHandle<SceneInstance> unloadHandle = Addressables.UnloadSceneAsync(
                sceneHandle,
                UnloadSceneOptions.UnloadAllEmbeddedSceneObjects,
                autoReleaseHandle: false);
            try
            {
                await unloadHandle.Task;
                if (unloadHandle.Status != AsyncOperationStatus.Succeeded)
                {
                    throw new InvalidOperationException("Failed to unload active scene.", unloadHandle.OperationException);
                }
            }
            finally
            {
                if (unloadHandle.IsValid())
                {
                    Addressables.Release(unloadHandle);
                }
            }
        }

        private static SceneLoader FindSceneLoader(Scene scene)
        {
            GameObject[] rootObjects = scene.GetRootGameObjects();
            for (int i = 0; i < rootObjects.Length; i++)
            {
                SceneLoader loader = rootObjects[i].GetComponentInChildren<SceneLoader>(includeInactive: true);
                if (loader != null)
                {
                    return loader;
                }
            }

            throw new InvalidOperationException($"Scene '{scene.name}' does not contain a SceneLoader component.");
        }
    }
}
