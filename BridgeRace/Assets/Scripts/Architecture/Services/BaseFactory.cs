using System.Threading;
using System.Threading.Tasks;
using Architecture.Services.Interfaces;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace Architecture.Services
{
    public class BaseFactory : IBaseFactory
    {
        private readonly IAssetProvider _assetProvider;
        private readonly DiContainer _container;

        public BaseFactory(DiContainer container, IAssetProvider assetProvider)
        {
            _container = container;
            _assetProvider = assetProvider;
        }

        public async Task<T> Create<T>(AssetReferenceGameObject reference, Vector3 position, Transform parent,
            CancellationToken cancellationToken) where T : Component
        {
            GameObject prefab = await _assetProvider.LoadSceneAsset(reference, cancellationToken);

            return _container.InstantiatePrefab(prefab, position, Quaternion.identity, parent).GetComponent<T>();
        }

        public async Task<Transform> CreateSceneRoot(AssetReferenceGameObject reference,
            CancellationToken cancellationToken)
        {
            GameObject prefab = await _assetProvider.LoadSceneAsset(reference, cancellationToken);

            return Object.Instantiate(prefab).transform;
        }

        public async Task<T> CreatePersistent<T>(AssetReferenceGameObject reference,
            CancellationToken cancellationToken) where T : Component
        {
            GameObject prefab = await _assetProvider.LoadPersistentAsset(reference, cancellationToken);
            GameObject instance = _container.InstantiatePrefab(prefab);
            instance.transform.SetParent(null);
            Object.DontDestroyOnLoad(instance);

            return instance.GetComponent<T>();
        }
    }
}
