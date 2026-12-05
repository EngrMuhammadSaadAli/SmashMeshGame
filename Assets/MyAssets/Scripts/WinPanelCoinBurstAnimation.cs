using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace NextLevelGames
{
    public class WinPanelCoinBurstAnimation : MonoBehaviour
    {
        [SerializeField] private Sprite coinSprite;
        [SerializeField, Min(1)] private int coinCount = 10;
        [SerializeField, Min(1)] private int rewardPerCoin = 5;
        [SerializeField, Min(1f)] private float coinSize = 54f;
        [SerializeField, Min(0f)] private float spawnRadius = 24f;
        [SerializeField, Min(0.05f)] private float travelDuration = 0.9f;
        [SerializeField, Min(0f)] private float stagger = 0.08f;

        private void OnEnable()
        {
            Play();
        }

        private void Play()
        {
            if (coinSprite == null || CoinsManager.Instance == null || CoinsManager.Instance.collectedCoinsText == null)
                return;

            RectTransform target = CoinsManager.Instance.collectedCoinsText.transform as RectTransform;
            if (target == null)
                return;

            bool playedSound = false;
            Vector3 targetPosition = target.position;

            for (int i = 0; i < coinCount; i++)
            {
                float angle = (Mathf.PI * 2f * i) / coinCount;
                Vector2 startOffset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * spawnRadius;
                GameObject coinObject = new GameObject("AnimatedCoin", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                coinObject.transform.SetParent(transform, false);

                RectTransform coinRect = coinObject.GetComponent<RectTransform>();
                coinRect.anchorMin = new Vector2(0.5f, 0.5f);
                coinRect.anchorMax = new Vector2(0.5f, 0.5f);
                coinRect.pivot = new Vector2(0.5f, 0.5f);
                coinRect.sizeDelta = new Vector2(coinSize, coinSize);
                coinRect.anchoredPosition = startOffset;

                Image coinImage = coinObject.GetComponent<Image>();
                coinImage.sprite = coinSprite;
                coinImage.preserveAspect = true;
                coinImage.raycastTarget = false;

                int reward = rewardPerCoin;
                coinRect.DOMove(targetPosition, travelDuration)
                    .SetDelay(i * stagger)
                    .SetEase(Ease.InCubic)
                    .OnComplete(() =>
                    {
                        if (CoinsManager.Instance != null)
                            CoinsManager.Instance.AddCoins(reward);

                        if (!playedSound && AudioManager.Instance != null)
                        {
                            AudioManager.Instance.Play("Coins");
                            playedSound = true;
                        }

                        Destroy(coinObject);
                    });

                coinRect.DORotate(new Vector3(0f, 0f, 360f), travelDuration, RotateMode.FastBeyond360)
                    .SetDelay(i * stagger)
                    .SetEase(Ease.Linear);
            }
        }

        private void OnDisable()
        {
            transform.DOKill();
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Transform coin = transform.GetChild(i);
                coin.DOKill();
                Destroy(coin.gameObject);
            }
        }
    }
}
