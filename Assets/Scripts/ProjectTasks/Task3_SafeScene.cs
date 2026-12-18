using UnityEngine;
using UnityEngine.SceneManagement;

namespace Classes
{
    public class Task3_SafeScene : MonoBehaviour
    {
        void Start()
        {
            bool result = TryLoadScene("UnknownScene");
            Debug.Log("Scene loaded: " + result);
        }

        public bool TryLoadScene(string name)
        {
            try
            {
                if (!Application.CanStreamedLevelBeLoaded(name))
                {
                    throw new System.Exception(
                        "Scene not found: " + name);
                }

                SceneManager.LoadScene(name);
                return true;
            }
            catch (System.Exception e)
            {
                Debug.LogError(e.Message);
                return false;
            }
        }
    }
}