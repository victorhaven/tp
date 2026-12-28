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
        private AsyncOperationHandle<SceneInstance> _activeSceneHandle;
        private bool _hasActiveScene;

        public SceneTransitioner(TransitionCoverView transitionCover, Camera fallbackCamera)
        {
            if (transitionCover == null)
            {
                throw new ArgumentNullException(nameof(transitionCover));
            }

            if (fallbackCamera == null)
            {
                throw new ArgumentNullException(nameof(fallbackCamera));
            }

            _transitionCover = transitionCover;
            _fallbackCamera = fallbackCamera;
        }

        public async Awaitable TransitionToAsync(
            AssetReferenceScene targetScene,
            SessionServices sessionServices,
            CancellationToken cancellationToken)
        {
            if (targetScene == null)
            {
                throw new ArgumentNullException(nameof(targetScene));
            }

            if (sessionServices == null)
            {
                throw new ArgumentNullException(nameof(sessionServices));
            }

            _transitionCover.Show();
            _fallbackCamera.enabled = true;

            if (_hasActiveScene)
            {
                await UnloadSceneHandleAsync(_activeSceneHandle);
                _hasActiveScene = false;
            }

            cancellationToken.ThrowIfCancellationRequested();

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

            if (cancellationToken.IsCancellationRequested)
            {
                await UnloadSceneHandleAsync(loadHandle);
                throw new OperationCanceledException(cancellationToken);
            }

            _activeSceneHandle = loadHandle;
            _hasActiveScene = true;
            SceneManager.SetActiveScene(sceneInstance.Scene);

            SceneLoader sceneLoader = FindSceneLoader(sceneInstance.Scene);
            sceneLoader.Initialize(sessionServices);

            _fallbackCamera.enabled = false;
            await Awaitable.NextFrameAsync(cancellationToken);
            _transitionCover.Hide();
        }

        public void Dispose()
        {
            if (!_hasActiveScene)
            {
                return;
            }

            _hasActiveScene = false;
            if (_activeSceneHandle.IsValid())
            {
                Addressables.Release(_activeSceneHandle);
            }
        }

        private static async Awaitable UnloadSceneHandleAsync(AsyncOperationHandle<SceneInstance> sceneHandle)
        {
            AsyncOperationHandle<SceneInstance> unloadHandle = Addressables.UnloadSceneAsync(
                sceneHandle,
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
