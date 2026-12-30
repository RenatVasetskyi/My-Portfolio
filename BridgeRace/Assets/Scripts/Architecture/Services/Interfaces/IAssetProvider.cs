using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Architecture.Services.Interfaces
{
    public interface IAssetProvider
    {
        /// <summary>Loads a prefab that stays in memory until <see cref="ReleaseSceneAssets" />.</summary>
        Task<GameObject> LoadSceneAsset(AssetReferenceGameObject reference, CancellationToken cancellationToken);

        /// <summary>Loads a prefab whose instances outlive scenes, such as the loading curtain. Never released.</summary>
        Task<GameObject> LoadPersistentAsset(AssetReferenceGameObject reference, CancellationToken cancellationToken);

        void ReleaseSceneAssets();
    }
}
