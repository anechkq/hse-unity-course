using UnityEngine;

namespace Prefab
{
    public class Task2_SpawnRandom : MonoBehaviour
    {
        public GameObject coinPrefab;
        int count = 10;

        void Start()
        {
            if (coinPrefab == null)
            {
                Debug.LogError("Coin prefab is not assigned!");
                return;
            }

            int createdCount = 0;
            for (int i = 0; i < count; i++)
            {
                float x = Random.Range(-5f, 5f);
                float z = Random.Range(-5f, 5f);
                Instantiate(coinPrefab, new Vector3(x, 1f, z), Quaternion.identity);
                createdCount++;
            }

            Debug.Log("Created coins: " + createdCount);
        }
    }
}
