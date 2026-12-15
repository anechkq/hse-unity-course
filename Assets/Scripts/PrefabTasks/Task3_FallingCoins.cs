using UnityEngine;

namespace Prefab
{
    public class Task3_FallingCoins : MonoBehaviour
    {
        public GameObject coinPrefab;

        void Start()
        {
            if (coinPrefab == null)
            {
                Debug.LogError("Coin prefab is not assigned!");
                return;
            }

            for (int i = 0; i < 5; i++)
            {
                Instantiate(
                    coinPrefab,
                    new Vector3(i * 2f - 4f, 5f, 0f),
                    Quaternion.identity
                );
            }
        }
    }
}
