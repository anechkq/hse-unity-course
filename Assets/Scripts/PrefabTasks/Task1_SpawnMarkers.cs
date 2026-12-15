using UnityEngine;

namespace Prefab
{
    public class Task1_SpawnMarkers : MonoBehaviour
    {
        public GameObject markerPrefab;

        void Start()
        {
            if (markerPrefab == null)
            {
                Debug.LogError("Marker prefab is not assigned!");
                return;
            }

            for (int i = 0; i < 5; i++)
            {
                GameObject marker = Instantiate(
                    markerPrefab,
                    new Vector3(i * 2f, 0f, 0f),
                    Quaternion.identity
                );
                Debug.Log(marker.name);
            }
        }
    }
}
