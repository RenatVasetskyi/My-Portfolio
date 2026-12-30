using System.Threading;
using System.Threading.Tasks;
using Architecture.Services.Interfaces;
using Architecture.States.Interfaces;
using Extensions;
using UI.Base;
using UnityEngine;

namespace Architecture.States
{
    /// <summary>
    ///     A state that is one scene: curtain down, load, build the scene's objects, curtain up. Leaving the state
    ///     halfway cancels whatever is still loading.
    /// </summary>
    public abstract class LoadSceneState : IState
    {
        private readonly IAssetProvider _assetProvider;
        private readonly ISceneLoader _sceneLoader;
        private readonly string _sceneName;
        private readonly IUIFactory _uiFactory;

        private CancellationTokenSource _cancellation;

        protected LoadSceneState(string sceneName, ISceneLoader sceneLoader, IUIFactory uiFactory,
            IAssetProvider assetProvider)
        {
            _sceneName = sceneName;
            _sceneLoader = sceneLoader;
            _uiFactory = uiFactory;
            _assetProvider = assetProvider;
        }

        public void Enter()
        {
            _cancellation = CancellationTokenSource.CreateLinkedTokenSource(Application.exitCancellationToken);
            Load(_cancellation.Token).Forget();
        }

        public void Exit()
        {
            _cancellation.Cancel();
            _cancellation.Dispose();
        }

        protected abstract Task Build(CancellationToken cancellationToken);

        private async Task Load(CancellationToken cancellationToken)
        {
            LoadingCurtain curtain = await _uiFactory.GetLoadingCurtain();
            cancellationToken.ThrowIfCancellationRequested();
            curtain.Show();

            await _sceneLoader.Load(_sceneName, cancellationToken);

            // Only now are the previous scene's objects gone, so nothing on screen still uses these assets.
            _assetProvider.ReleaseSceneAssets();

            await Build(cancellationToken);
            curtain.Hide();
        }
    }
}
