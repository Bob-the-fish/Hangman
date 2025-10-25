using UnityEngine;

public class ExitGameScript : MonoBehaviour
{
    public void Start()
    {
        Debug.Log("GotHere3");
    }

    public void ExitToDesktp()
    {
#if UNITY_EDITOR
        Debug.Log("GotHere1");
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Debug.Log("GotHere2");
        Application.Quit();
    }
}

