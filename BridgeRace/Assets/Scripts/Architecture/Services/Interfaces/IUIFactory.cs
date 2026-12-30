using System.Threading;
using System.Threading.Tasks;
using UI.Base;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Architecture.Services.Interfaces
{
    public interface IUIFactory
    {
        /// <summary>The one curtain of the application, created on the first call.</summary>
        Task<LoadingCurtain> GetLoadingCurtain();

        Task CreateFullScreenWindow(AssetReferenceGameObject prefab, Transform parent,
            CancellationToken cancellationToken);
    }
}
