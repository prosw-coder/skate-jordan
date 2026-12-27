using UnityEngine;

namespace SkateJordan
{
    /// <summary>
    /// Recycles a row of equal-length track tiles in front of the runner.
    /// Arrange tiles end-to-end on the Z axis and assign the player transform.
    /// </summary>
    public sealed class TrackTileLooper : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private Transform[] tiles;
        [SerializeField, Min(1f)] private float tileLength = 40f;
        [SerializeField, Min(0f)] private float recycleBehindDistance = 20f;

        private void Start()
        {
            if (player == null)
            {
                RunnerController runner = FindObjectOfType<RunnerController>();
                if (runner != null) player = runner.transform;
            }
        }

        private void Update()
        {
            if (player == null || tiles == null || tiles.Length == 0) return;

            for (int i = 0; i < tiles.Length; i++)
            {
                Transform tile = tiles[i];
                if (tile == null) continue;

                if (player.position.z - tile.position.z > tileLength + recycleBehindDistance)
                {
                    float furthestZ = tile.position.z;
                    for (int j = 0; j < tiles.Length; j++)
                    {
                        if (tiles[j] != null)
                            furthestZ = Mathf.Max(furthestZ, tiles[j].position.z);
                    }

                    tile.position = new Vector3(tile.position.x, tile.position.y, furthestZ + tileLength);
                }
            }
        }
    }
}
