using UnityEngine;

namespace Methods
{
    public class Task5_SumCost : MonoBehaviour
    {
        public int[] lodCosts = { 100, 50, 20 };

        void Start()
        {
            int fixedTotal = SumCost(100, 50, 20);
            Debug.Log("Fixed LOD cost: " + fixedTotal);

            int arrayTotal = SumCost(lodCosts);
            Debug.Log("LOD cost from Inspector: " + arrayTotal);
        }

        int SumCost(params int[] costs)
        {
            int total = 0;
            foreach (int cost in costs)
            {
                total += cost;
            }
            return total;
        }
    }
}
