using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Play : MonoBehaviour
{
    // Function to load a specific scene by its build index
    public void LoadScene()
    {
        SceneManager.LoadScene(1);
    }

}
