using System.Threading;
using System.Threading.Tasks;
using Architecture.Services.Interfaces;
using Data;
using UI.Base;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Architecture.Services
{
    public class UIFactory : IUIFactory
    {
        private readonly IBaseFactory _baseFactory;
        private readonly GameSettings _gameSettings;

        private Task<LoadingCurtain> _loadingCurtain;

        public UIFactory(IBaseFactory baseFactory, GameSettings gameSettings)
        {
            _baseFactory = baseFactory;
            _gameSettings = gameSettings;
        }

        public Task<LoadingCurtain> GetLoadingCurtain()
        {
            // The task is kept, not the curtain, so two callers during the first load still share one curtain.
            if (_loadingCurtain == null || _loadingCurtain.IsFaulted)
                _loadingCurtain = _baseFactory.CreatePersistent<LoadingCurtain>
                    (_gameSettings.Prefabs.LoadingCurtain, Application.exitCancellationToken);

            return _loadingCurtain;
        }

        public async Task CreateFullScreenWindow(AssetReferenceGameObject prefab, Transform parent,
            CancellationToken cancellationToken)
        {
            RectTransform window = await _baseFactory.Create<RectTransform>
                (prefab, Vector3.zero, parent, cancellationToken);

            StretchToFullScreen(window);
        }

        private static void StretchToFullScreen(RectTransform rectTransform)
        {
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.sizeDelta = Vector2.zero;
            rectTransform.localScale = Vector3.one;
            rectTransform.localPosition = Vector3.zero;
        }
    }
}
