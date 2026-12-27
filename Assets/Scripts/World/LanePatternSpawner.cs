using UnityEngine;

namespace SkateJordan
{
    /// <summary>
    /// Lightweight prototype spawner for obstacle and coin prefabs.
    /// Replace with pooled, authored track segments before production.
    /// </summary>
    public sealed class LanePatternSpawner : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform player;
        [SerializeField] private GameObject[] obstaclePrefabs;
        [SerializeField] private GameObject coinPrefab;

        [Header("Track")]
        [SerializeField, Min(10f)] private float spawnAheadDistance = 65f;
        [SerializeField, Min(5f)] private float spawnInterval = 18f;
        [SerializeField, Min(0.1f)] private float laneWidth = 2.5f;
        [SerializeField] private float groundY = 0.5f;

        private float nextSpawnZ;

        private void Start()
        {
            if (player == null)
            {
                RunnerController runner = FindObjectOfType<RunnerController>();
                if (runner != null) player = runner.transform;
            }

            if (player != null)
                nextSpawnZ = player.position.z + 25f;
        }

        private void Update()
        {
            if (player == null || (RunManager.Instance != null && !RunManager.Instance.IsRunning))
                return;

            while (nextSpawnZ < player.position.z + spawnAheadDistance)
            {
                SpawnPattern(nextSpawnZ);
                nextSpawnZ += spawnInterval;
            }
        }

        private void SpawnPattern(float z)
        {
            int blockedLane = Random.Range(0, 3);
            if (obstaclePrefabs != null && obstaclePrefabs.Length > 0)
            {
                GameObject prefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
                Vector3 obstaclePosition = new Vector3((blockedLane - 1) * laneWidth, groundY, z);
                GameObject obstacle = Instantiate(prefab, obstaclePosition, prefab.transform.rotation);\n                obstacle.AddComponent<DespawnBehindRunner>().Initialize(player);
            }

            if (coinPrefab != null)
            {
                int coinLane = Random.Range(0, 3);
                if (coinLane == blockedLane) coinLane = (coinLane + 1) % 3;

                for (int i = 0; i < 5; i++)
                {
                    Vector3 coinPosition = new Vector3((coinLane - 1) * laneWidth, groundY + 1.1f, z + i * 1.8f);
                    GameObject coin = Instantiate(coinPrefab, coinPosition, coinPrefab.transform.rotation);\n                    coin.AddComponent<DespawnBehindRunner>().Initialize(player);
                }
            }
        }
    }
}
