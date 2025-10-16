using UnityEngine;

public class MenuSystem : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OnEscapePressed();
        }
    }
    void OnEscapePressed()
    {
        Application.Quit();
    }
}
