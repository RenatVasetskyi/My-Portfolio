using System.Threading;
using System.Threading.Tasks;
using Architecture.Services.Interfaces;
using Data;
using UnityEngine;

namespace Architecture.States
{
    public class LoadMainMenuState : LoadSceneState
    {
        private const string MainMenuScene = "MainMenu";

        private readonly IBaseFactory _baseFactory;
        private readonly AddressablePrefabs _prefabs;
        private readonly IUIFactory _uiFactory;

        public LoadMainMenuState(ISceneLoader sceneLoader, IBaseFactory baseFactory, IUIFactory uiFactory,
            IAssetProvider assetProvider, GameSettings gameSettings)
            : base(MainMenuScene, sceneLoader, uiFactory, assetProvider)
        {
            _baseFactory = baseFactory;
            _uiFactory = uiFactory;
            _prefabs = gameSettings.Prefabs;
        }

        protected override async Task Build(CancellationToken cancellationToken)
        {
            Transform root = await _baseFactory.CreateSceneRoot(_prefabs.BaseParent, cancellationToken);

            Camera camera = await _baseFactory.Create<Camera>
                (_prefabs.MainMenuCamera, Vector3.zero, root, cancellationToken);

            Canvas canvas = await _baseFactory.Create<Canvas>
                (_prefabs.BaseCanvas, Vector3.zero, root, cancellationToken);
            canvas.worldCamera = camera;

            await _uiFactory.CreateFullScreenWindow(_prefabs.MainMenuWindow, canvas.transform, cancellationToken);
        }
    }
}
