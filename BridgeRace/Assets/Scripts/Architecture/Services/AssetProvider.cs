using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Architecture.Services.Interfaces;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Architecture.Services
{
    /// <summary>
    ///     Keeps exactly one Addressables handle per asset. A second request for the same key, even while the first is
    ///     still loading, waits on that handle, so every handle taken is one that is released.
    /// </summary>
    public class AssetProvider : IAssetProvider
    {
        private readonly Dictionary<string, AsyncOperationHandle<GameObject>> _persistentHandles = new();
        private readonly Dictionary<string, AsyncOperationHandle<GameObject>> _sceneHandles = new();

        public Task<GameObject> LoadSceneAsset(AssetReferenceGameObject reference, CancellationToken cancellationToken)
        {
            return Load(_sceneHandles, reference, cancellationToken);
        }

        public Task<GameObject> LoadPersistentAsset(AssetReferenceGameObject reference,
            CancellationToken cancellationToken)
        {
            return Load(_persistentHandles, reference, cancellationToken);
        }

        public void ReleaseSceneAssets()
        {
            foreach (AsyncOperationHandle<GameObject> handle in _sceneHandles.Values)
                Addressables.Release(handle);

            _sceneHandles.Clear();
        }

        private static async Task<GameObject> Load(Dictionary<string, AsyncOperationHandle<GameObject>> handles,
            AssetReferenceGameObject reference, CancellationToken cancellationToken)
        {
            string key = reference.AssetGUID;

            if (!handles.TryGetValue(key, out AsyncOperationHandle<GameObject> handle))
            {
                handle = Addressables.LoadAssetAsync<GameObject>(key);
                handles.Add(key, handle);
            }

            await handle.Task;

            // Checked before the handle is touched: whoever cancelled this load may have released it already.
            cancellationToken.ThrowIfCancellationRequested();

            if (handle.Status != AsyncOperationStatus.Succeeded)
                throw new InvalidOperationException($"Addressable {key} failed to load.", handle.OperationException);

            return handle.Result;
        }
    }
}
