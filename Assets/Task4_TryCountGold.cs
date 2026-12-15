using UnityEngine;

namespace Methods
{
    public class Task4_TryCountGold : MonoBehaviour
    {
        public GameObject[] coins;
        public int goldValue = 5;

        void Start()
        {
            if (TryCountGold(coins, goldValue, out int count))
            {
                Debug.Log("Gold coins: " + count);
            }
            else
            {
                Debug.Log("No gold coins");
            }
        }

        bool TryCountGold(GameObject[] coins, int goldValue, out int count)
        {
            count = 0;

            foreach (GameObject coin in coins)
            {
                if (coin == null)
                {
                    continue;
                }

                // Reuses the existing CoinData component from 07-while.
                global::CoinData data = coin.GetComponent<global::CoinData>();
                if (data != null && data.value >= goldValue)
                {
                    count++;
                }
            }

            return count > 0;
        }
    }
}
