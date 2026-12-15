using System.Collections;
using UnityEngine;

namespace Objects
{
    public class Task4_Spawner : MonoBehaviour
    {
        public GameObject bonusPrefab;
        Coroutine waveRoutine;

        void Start()
        {
            waveRoutine = StartCoroutine(SpawnWave());
            StartCoroutine(StopAfter());
        }

        IEnumerator SpawnWave()
        {
            if (bonusPrefab == null)
            {
                Debug.LogWarning("Bonus prefab is not assigned!");
                yield break;
            }

            while (true)
            {
                Vector3 position = transform.position + new Vector3(
                    Random.Range(-4f, 4f),
                    1f,
                    Random.Range(-4f, 4f)
                );
                Instantiate(bonusPrefab, position, Quaternion.identity);
                yield return new WaitForSeconds(2f);
            }
        }

        IEnumerator StopAfter()
        {
            yield return new WaitForSeconds(10f);

            if (waveRoutine != null)
                StopCoroutine(waveRoutine);

            Debug.Log("Bonus spawning stopped");
        }
    }
}
