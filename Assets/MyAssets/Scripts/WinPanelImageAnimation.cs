using DG.Tweening;
using UnityEngine;

namespace NextLevelGames
{
    public enum WinPanelImageAnimationKind
    {
        RiseFromAbove,
        RotateContinuously
    }

    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public class WinPanelImageAnimation : MonoBehaviour
    {
        [SerializeField] private WinPanelImageAnimationKind animationKind;
        [SerializeField] private float duration = 0.8f;
        [SerializeField] private float rotationDuration = 5f;

        private RectTransform imageRect;
        private Vector2 restingPosition;
        private Vector3 restingScale;
        private Quaternion restingRotation;
        private bool hasRestingPose;

        private void OnEnable()
        {
            imageRect = (RectTransform)transform;
            imageRect.DOKill();

            if (!hasRestingPose)
            {
                restingPosition = imageRect.anchoredPosition;
                restingScale = imageRect.localScale;
                restingRotation = imageRect.localRotation;
                hasRestingPose = true;
            }
            else
            {
                RestoreRestingPose();
            }

            switch (animationKind)
            {
                case WinPanelImageAnimationKind.RiseFromAbove:
                    AnimateRiseFromAbove();
                    break;
                case WinPanelImageAnimationKind.RotateContinuously:
                    AnimateRotation();
                    break;
            }
        }

        private void AnimateRiseFromAbove()
        {
            RectTransform panelRect = transform.parent as RectTransform;
            float panelHeight = panelRect != null ? panelRect.rect.height : Screen.height;
            float travelDistance = Mathf.Max(panelHeight, Screen.height) + imageRect.rect.height;
            imageRect.anchoredPosition = restingPosition + Vector2.up * travelDistance;
            imageRect.localScale = restingScale * 0.85f;

            Sequence entrance = DOTween.Sequence();
            entrance.Append(imageRect.DOAnchorPos(restingPosition, duration).SetEase(Ease.OutCubic));
            entrance.Join(imageRect.DOScale(restingScale, duration).SetEase(Ease.OutBack));
        }

        private void AnimateRotation()
        {
            Vector3 targetRotation = restingRotation.eulerAngles + Vector3.forward * 360f;
            imageRect.DOLocalRotate(targetRotation, rotationDuration, RotateMode.FastBeyond360)
                .SetEase(Ease.Linear)
                .SetLoops(-1, LoopType.Restart);
        }

        private void OnDisable()
        {
            if (imageRect == null)
                return;

            imageRect.DOKill();
            RestoreRestingPose();
        }

        private void RestoreRestingPose()
        {
            imageRect.anchoredPosition = restingPosition;
            imageRect.localScale = restingScale;
            imageRect.localRotation = restingRotation;
        }
    }
}
