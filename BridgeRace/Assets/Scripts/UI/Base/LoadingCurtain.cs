using UnityEngine;

namespace UI.Base
{
    public class LoadingCurtain : MonoBehaviour
    {
        private const float FadeDuration = 1f;

        [SerializeField] private CanvasGroup _canvasGroup;

        public void Show()
        {
            LeanTween.cancel(gameObject);
            _canvasGroup.alpha = 1f;
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            LeanTween.value(gameObject, 1f, 0f, FadeDuration)
                .setOnUpdate(alpha => _canvasGroup.alpha = alpha)
                .setOnComplete(() => gameObject.SetActive(false));
        }
    }
}
