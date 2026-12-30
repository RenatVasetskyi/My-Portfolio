using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Architecture.Services.Interfaces
{
    /// <summary>
    ///     Loads a prefab, instantiates it and returns the component asked for. Nothing is created once the token is
    ///     cancelled, so a load that finishes late cannot leave an object in a scene that has moved on.
    /// </summary>
    public interface IBaseFactory
    {
        /// <summary>Creates an object with its dependencies injected.</summary>
        Task<T> Create<T>(AssetReferenceGameObject reference, Vector3 position, Transform parent,
            CancellationToken cancellationToken) where T : Component;

        /// <summary>Creates a root object of the active scene, without injection.</summary>
        Task<Transform> CreateSceneRoot(AssetReferenceGameObject reference, CancellationToken cancellationToken);

        /// <summary>Creates an injected object that survives scene changes.</summary>
        Task<T> CreatePersistent<T>(AssetReferenceGameObject reference, CancellationToken cancellationToken)
            where T : Component;
    }
}
