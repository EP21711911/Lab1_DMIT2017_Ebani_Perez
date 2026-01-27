using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Play : MonoBehaviour
{
    public static int CurrentScene = 0;

    // Function to load a specific scene by its build index
    public void LoadScene()
    {
        CurrentScene ++;
        SceneManager.LoadScene(CurrentScene);
    }

}
