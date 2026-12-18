using UnityEngine;

namespace Project
{
    public class Task3_SafeGet : MonoBehaviour
    {
        void Start()
        {
            Transform tr = GetSafeComponent<Transform>(gameObject);

            if (tr != null)
            {
                Debug.Log("Transform found");
            }

            GetSafeComponent<Rigidbody>(gameObject);
        }

        public T GetSafeComponent<T>(GameObject obj)
            where T : Component
        {
            if (obj != null)
            {
                T component = obj.GetComponent<T>();

                if (component != null)
                {
                    return component;
                }
            }

            Debug.LogWarning("Component not found: " + typeof(T).Name);
            return null;
        }
    }
}