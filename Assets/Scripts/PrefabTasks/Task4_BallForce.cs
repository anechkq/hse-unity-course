using UnityEngine;

namespace Prefab
{
    public class Task4_BallForce : MonoBehaviour
    {
        Rigidbody rb;
        bool fallReported;

        void Start()
        {
            rb = GetComponent<Rigidbody>();
            if (rb == null)
            {
                Debug.LogError("A Rigidbody component is required on the ball!");
                return;
            }

            rb.AddForce(Vector3.up * 8f, ForceMode.Impulse);
        }

        void FixedUpdate()
        {
            if (!fallReported && transform.position.y < -2f)
            {
                Debug.Log("Ball fell");
                fallReported = true;
            }
        }
    }
}
