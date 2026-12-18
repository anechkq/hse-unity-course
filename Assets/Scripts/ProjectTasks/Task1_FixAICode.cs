using UnityEngine;

namespace Project
{
    public class Task1_FixAICode : MonoBehaviour
    {
        public GameObject prefab;

        private float timer = 0f;

        void FixedUpdate()
        {
            timer += Time.fixedDeltaTime;

            if (timer >= 2f)
            {
                timer = 0f;
                Spawn();
            }
        }

        void Spawn()
        {
            if (prefab == null)
                return;

            GameObject obj = Instantiate(
                prefab, transform.position,
                Quaternion.identity);

            Rigidbody rb = obj.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.AddForce(Vector3.up * 5f,
                    ForceMode.Impulse);
            }

            Destroy(obj, 3f);
        }
    }
}
