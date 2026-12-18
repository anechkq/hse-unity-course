using System.Collections.Generic;
using UnityEngine;

namespace Classes
{
    public class Task2_Scores : MonoBehaviour
    {
        void Start()
        {
            Dictionary<string, int> scores = new Dictionary<string, int>();

            scores.Add("Anna", 100);
            scores.Add("Gilyana", 200);
            scores.Add("Alex", 150);

            scores["Anna"] = 300;

            foreach (var player in scores)
            {
                Debug.Log(player.Key + ": " + player.Value);
            }

            if (scores.ContainsKey("Max"))
            {
                Debug.Log(scores["Max"]);
            }
            else
            {
                Debug.Log("Not found");
            }
        }
    }
}