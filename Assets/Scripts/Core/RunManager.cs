using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SkateJordan
{
    public sealed class RunManager : MonoBehaviour
    {
        public static RunManager Instance { get; private set; }

        public event Action<int> CoinsChanged;
        public event Action<float> DistanceChanged;
        public event Action<int> ScoreChanged;
        public event Action RunEnded;

        [SerializeField, Min(0f)] private float scorePerMeter = 1f;

        public bool IsRunning { get; private set; }
        public int Coins { get; private set; }
        public int Score { get; private set; }
        public int BestScore { get; private set; }
        public float Distance { get; private set; }

        private Vector3 startPosition;
        private Transform trackedPlayer;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            BestScore = PlayerPrefs.GetInt("SKJ_BestScore", 0);
        }

        public void BeginRun(Transform player)
        {
            trackedPlayer = player;
            startPosition = player.position;
            Coins = 0;
            Score = 0;
            Distance = 0f;
            IsRunning = true;
            CoinsChanged?.Invoke(Coins);
            DistanceChanged?.Invoke(Distance);
            ScoreChanged?.Invoke(Score);
        }

        private void Update()
        {
            if (!IsRunning || trackedPlayer == null) return;

            Distance = Mathf.Max(0f, trackedPlayer.position.z - startPosition.z);
            int nextScore = Mathf.FloorToInt(Distance * scorePerMeter) + Coins * 10;

            DistanceChanged?.Invoke(Distance);
            if (nextScore != Score)
            {
                Score = nextScore;
                ScoreChanged?.Invoke(Score);
            }
        }

        public void AddCoin(int amount = 1)
        {
            if (!IsRunning || amount <= 0) return;
            Coins += amount;
            CoinsChanged?.Invoke(Coins);

            Score = Mathf.FloorToInt(Distance * scorePerMeter) + Coins * 10;
            ScoreChanged?.Invoke(Score);
        }

        public void EndRun()
        {
            if (!IsRunning) return;
            IsRunning = false;
            if (Score > BestScore)
            {
                BestScore = Score;
                PlayerPrefs.SetInt("SKJ_BestScore", BestScore);
                PlayerPrefs.Save();
            }
            RunEnded?.Invoke();
        }

        public void RestartScene()
        {
            Scene active = SceneManager.GetActiveScene();
            SceneManager.LoadScene(active.buildIndex);
        }
    }
}
