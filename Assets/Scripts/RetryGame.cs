using UnityEngine;
using UnityEngine.SceneManagement;

public class RetryGame : MonoBehaviour
{
    // Update is called once per frame
    public void ReloadLevel()
    {
         SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); 
         //This shouldnt be in update, this needs to be in a public void ReloadLevel() so that you can attach it to a button
    }
}
