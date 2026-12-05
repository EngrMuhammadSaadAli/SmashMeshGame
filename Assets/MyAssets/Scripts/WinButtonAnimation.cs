using DG.Tweening;
using UnityEngine;

namespace NextLevelGames
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public class WinButtonAnimation : MonoBehaviour
    {
        [SerializeField] private float entranceDuration = 0.7f;
        [SerializeField] private float popScale = 1.1f;
        [SerializeField] private float popDuration = 0.35f;

        private RectTransform buttonRect;
        private Vector2 restingPosition;
        private Vector3 restingScale;
        private bool hasRestingPose;

        private void OnEnable()
        {
            buttonRect = (RectTransform)transform;
            buttonRect.DOKill();

            if (!hasRestingPose)
            {
                restingPosition = buttonRect.anchoredPosition;
                restingScale = buttonRect.localScale;
                hasRestingPose = true;
            }
            else
            {
                buttonRect.anchoredPosition = restingPosition;
                buttonRect.localScale = restingScale;
            }

            RectTransform panelRect = transform.parent as RectTransform;
            float panelHeight = panelRect != null ? panelRect.rect.height : Screen.height;
            float travelDistance = Mathf.Max(panelHeight, Screen.height) + buttonRect.rect.height;
            buttonRect.anchoredPosition = restingPosition + Vector2.down * travelDistance;
            buttonRect.localScale = restingScale * 0.8f;

            Sequence entrance = DOTween.Sequence();
            entrance.Append(buttonRect.DOAnchorPos(restingPosition, entranceDuration).SetEase(Ease.OutCubic));
            entrance.Join(buttonRect.DOScale(restingScale, entranceDuration).SetEase(Ease.OutBack));
            entrance.OnComplete(() =>
            {
                if (!this || !isActiveAndEnabled)
                    return;

                buttonRect.DOScale(restingScale * popScale, popDuration)
                    .SetEase(Ease.OutBack)
                    .SetLoops(-1, LoopType.Yoyo);
            });
        }

        private void OnDisable()
        {
            if (buttonRect == null)
                return;

            buttonRect.DOKill();
            if (hasRestingPose)
            {
                buttonRect.anchoredPosition = restingPosition;
                buttonRect.localScale = restingScale;
            }
        }
    }
}
