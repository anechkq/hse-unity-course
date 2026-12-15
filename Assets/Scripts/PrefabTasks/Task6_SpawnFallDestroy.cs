using UnityEngine;

namespace Prefab
{
    public class Task6_SpawnFallDestroy : MonoBehaviour
    {
        public GameObject coinPrefab;
        int spawnedCount = 8;

        int frameCount;
        float elapsedTime;

        void Start()
        {
            if (coinPrefab == null)
            {
                Debug.LogError("Coin prefab is not assigned!");
                enabled = false;
                return;
            }

            for (int i = 0; i < spawnedCount; i++)
            {
                float x = Random.Range(-4f, 4f);
                float z = Random.Range(-4f, 4f);
                Instantiate(coinPrefab, new Vector3(x, 6f, z), Quaternion.identity);
            }
        }

        void Update()
        {
            // Count frames, but use elapsed game time so this works at any FPS.
            frameCount++;
            elapsedTime += Time.deltaTime;
            if (elapsedTime >= 1f)
            {
                int coinsInScene = FindObjectsByType<Task5_CoinFall>(FindObjectsSortMode.None).Length;
                Debug.Log("Coins in scene: " + coinsInScene);
                frameCount = 0;
                elapsedTime -= 1f;
            }
        }
    }
}
