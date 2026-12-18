using System.Collections.Generic;
using UnityEngine;

namespace Classes
{
    public class Coin
    {
        public int value;
        public string name;

        public Coin(int value, string name)
        {
            this.value = value;
            this.name = name;
        }

        public string Describe()
        {
            return name + ": " + value;
        }
    }

    public class Task1_Inventory : MonoBehaviour
    {
        void Start()
        {
            List<Coin> coins = new List<Coin>();

            coins.Add(new Coin(1, "Bronze"));
            coins.Add(new Coin(5, "Silver"));
            coins.Add(new Coin(10, "Gold"));

            int total = 0;

            foreach (Coin coin in coins)
            {
                Debug.Log(coin.Describe());
                total += coin.value;
            }

            Debug.Log("Total: " + total);
        }
    }
}