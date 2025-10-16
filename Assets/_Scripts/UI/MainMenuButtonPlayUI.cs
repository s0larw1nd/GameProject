using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuButtonPlayUI : MonoBehaviour
{
    public void Play()
    {
        SceneManager.LoadScene(1);
    }
}
