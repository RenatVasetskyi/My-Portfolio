using System.Threading.Tasks;
using Architecture.Services.Interfaces;
using Data;
using Extensions;
using Game.BridgeConstruction;
using Game.Generation.Interfaces;
using Game.Levels;
using UnityEngine;
using Zenject;

namespace Game.Generation
{
    /// <summary>Keeps one tile on its spot: a while after a tile is taken, the next one appears.</summary>
    public class TileGenerator : MonoBehaviour, ITileGenerator
    {
        private const float RegenerationDelay = 3f;

        [SerializeField] private Platform _platform;

        private IBaseFactory _baseFactory;
        private BridgeTile _currentTile;
        private GameSettings _gameSettings;

        [Inject]
        public void Construct(IBaseFactory baseFactory, GameSettings gameSettings)
        {
            _baseFactory = baseFactory;
            _gameSettings = gameSettings;
        }

        public void RegenerateTile()
        {
            _platform.Tiles.Remove(_currentTile);

            Generate(RegenerationDelay).Forget();
        }

        private void Awake()
        {
            Generate(0f).Forget();
        }

        private async Task Generate(float delay)
        {
            await Awaitable.WaitForSecondsAsync(delay, destroyCancellationToken);

            _currentTile = await _baseFactory.Create<BridgeTile>
                (_gameSettings.Prefabs.BridgeTile, transform.position, transform, destroyCancellationToken);
            _currentTile.Initialize(this);

            _platform.Tiles.Add(_currentTile);
        }
    }
}
