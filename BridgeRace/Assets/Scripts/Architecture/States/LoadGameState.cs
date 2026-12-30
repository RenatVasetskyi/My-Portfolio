using System.Threading;
using System.Threading.Tasks;
using Architecture.Services.Interfaces;
using Data;
using Game.Camera;
using Game.Character;
using Game.Character.AI;
using Game.Levels;
using UI.Game;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Architecture.States
{
    public class LoadGameState : LoadSceneState
    {
        private const string GameScene = "Game";

        private readonly IBaseFactory _baseFactory;
        private readonly ILevelProgressService _levelProgressService;
        private readonly AddressablePrefabs _prefabs;

        public LoadGameState(ISceneLoader sceneLoader, IBaseFactory baseFactory, IUIFactory uiFactory,
            IAssetProvider assetProvider, GameSettings gameSettings, ILevelProgressService levelProgressService)
            : base(GameScene, sceneLoader, uiFactory, assetProvider)
        {
            _baseFactory = baseFactory;
            _levelProgressService = levelProgressService;
            _prefabs = gameSettings.Prefabs;
        }

        protected override async Task Build(CancellationToken cancellationToken)
        {
            Transform root = await _baseFactory.CreateSceneRoot(_prefabs.BaseParent, cancellationToken);

            Camera gameCamera = await _baseFactory.Create<Camera>
                (_prefabs.GameCamera, Vector3.zero, root, cancellationToken);
            Camera uiCamera = await _baseFactory.Create<Camera>
                (_prefabs.UICamera, Vector3.zero, root, cancellationToken);
            gameCamera.GetUniversalAdditionalCameraData().cameraStack.Add(uiCamera);

            GameView gameView = await _baseFactory.Create<GameView>
                (_prefabs.GameView, Vector3.zero, root, cancellationToken);
            gameView.GetComponent<Canvas>().worldCamera = uiCamera;

            Level level = await _baseFactory.Create<Level>
                (_levelProgressService.GetCurrentLevel().Prefab, Vector3.zero, root, cancellationToken);
            gameView.Initialize(level.Finish);

            Player player = await _baseFactory.Create<Player>
                (_prefabs.Player, level.PlayerSpawnPoint.position, root, cancellationToken);
            player.Initialize(gameView.Joystick);
            gameCamera.GetComponent<CameraFollowTarget>().Initialize(player.transform);

            Bot bot = await _baseFactory.Create<Bot>
                (_prefabs.Bot, level.BotSpawnPoint.position, root, cancellationToken);
            bot.Initialize(level.Platforms, level.Finish);
        }
    }
}
