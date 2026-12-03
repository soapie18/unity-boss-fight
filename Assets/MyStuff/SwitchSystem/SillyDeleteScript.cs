using UnityEditor.SceneManagement;
using UnityEngine;

public class SillyDeleteScript : MonoBehaviour
{
    private Switch toggleableSwitch;

    private void Awake()
    {
        toggleableSwitch = GetComponent<Switch>();

    }

    private void Start()
    {
        Destroy(toggleableSwitch.gameObject);
    }
}
