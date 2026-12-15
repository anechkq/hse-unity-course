using UnityEngine;

namespace Methods
{
    public class Task6_Highlight : MonoBehaviour
    {
        public GameObject[] markers;

        void Start()
        {
            foreach (GameObject marker in markers)
            {
                Highlight(marker);
            }

            if (markers != null && markers.Length > 0)
            {
                Highlight(markers[0], Color.yellow);
            }
        }

        void Highlight(GameObject obj)
        {
            Highlight(obj, Color.green);
        }

        void Highlight(GameObject obj, Color color)
        {
            if (obj == null)
            {
                return;
            }

            Renderer renderer = obj.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = color;
            }
        }
    }
}
