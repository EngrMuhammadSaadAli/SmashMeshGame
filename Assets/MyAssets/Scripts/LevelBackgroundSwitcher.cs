using UnityEngine;

namespace NextLevelGames
{
    /// <summary>
    /// Alternates the gameplay background between day and night by level number.
    /// Odd levels use the day background; even levels use the night background.
    /// </summary>
    public sealed class LevelBackgroundSwitcher : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer backgroundRenderer;
        [SerializeField] private Sprite dayBackground;
        [SerializeField] private Sprite nightBackground;

        private void Awake()
        {
            if (backgroundRenderer == null)
            {
                Debug.LogError("[LevelBackgroundSwitcher] Assign the gameplay background SpriteRenderer.", this);
                return;
            }

            int level = SecurePlayerPrefs.GetInt("Level", 1);
            bool useNight = level % 2 == 0;
            Sprite selectedBackground = useNight ? nightBackground : dayBackground;

            if (selectedBackground == null)
            {
                Debug.LogError($"[LevelBackgroundSwitcher] The {(useNight ? "night" : "day")} background sprite is not assigned.", this);
                return;
            }

            backgroundRenderer.sprite = selectedBackground;
        }
    }
}
