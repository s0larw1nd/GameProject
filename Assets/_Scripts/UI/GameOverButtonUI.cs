using UnityEngine;

public class GameOverButtonUI : MonoBehaviour
{
    public void Restart()
    {
        gameObject.SetActive(false);
        RestartGameGA restartGameGA = new();
        ActionSystem.Instance.CancelReactions();
        ActionSystem.Instance.Clear();
        ActionSystem.Instance.Perform(restartGameGA);
    }
    
    public void CloseGame()
    {
        Application.Quit();
    }
}
