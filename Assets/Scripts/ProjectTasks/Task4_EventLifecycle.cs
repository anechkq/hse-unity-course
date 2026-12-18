using System;
using UnityEngine;

namespace Project
{
    public class GameManager
    {
        public static event Action<int> OnScoreChanged;

        public static void ChangeScore(int score)
        {
            OnScoreChanged?.Invoke(score);
        }
    }

    public class Task4_EventLifecycle : MonoBehaviour
    {
        void Start()
        {
            GameManager.OnScoreChanged += HandleScoreChanged;

            GameManager.ChangeScore(100);
            GameManager.ChangeScore(200);
            GameManager.ChangeScore(300);
        }

        void OnDestroy()
        {
            GameManager.OnScoreChanged -= HandleScoreChanged;
        }

        void HandleScoreChanged(int score)
        {
            Debug.Log("Score changed: " + score);
        }
    }
}