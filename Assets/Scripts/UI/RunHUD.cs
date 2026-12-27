using TMPro;
using UnityEngine;

namespace SkateJordan
{
    public sealed class RunHUD : MonoBehaviour
    {
        [SerializeField] private TMP_Text distanceLabel;
        [SerializeField] private TMP_Text scoreLabel;
        [SerializeField] private TMP_Text coinsLabel;
        [SerializeField] private GameObject gameOverPanel;

        private void OnEnable()
        {
            if (RunManager.Instance == null) return;
            RunManager.Instance.DistanceChanged += UpdateDistance;
            RunManager.Instance.ScoreChanged += UpdateScore;
            RunManager.Instance.CoinsChanged += UpdateCoins;
            RunManager.Instance.RunEnded += ShowGameOver;
        }

        private void OnDisable()
        {
            if (RunManager.Instance == null) return;
            RunManager.Instance.DistanceChanged -= UpdateDistance;
            RunManager.Instance.ScoreChanged -= UpdateScore;
            RunManager.Instance.CoinsChanged -= UpdateCoins;
            RunManager.Instance.RunEnded -= ShowGameOver;
        }

        private void Start()
        {
            if (gameOverPanel != null) gameOverPanel.SetActive(false);
        }

        private void UpdateDistance(float meters)
        {
            if (distanceLabel != null) distanceLabel.text = $"{meters:0} m";
        }

        private void UpdateScore(int score)
        {
            if (scoreLabel != null) scoreLabel.text = score.ToString("N0");
        }

        private void UpdateCoins(int coins)
        {
            if (coinsLabel != null) coinsLabel.text = coins.ToString();
        }

        private void ShowGameOver()
        {
            if (gameOverPanel != null) gameOverPanel.SetActive(true);
        }

        public void OnRestartPressed()
        {
            RunManager.Instance?.RestartScene();
        }
    }
}
