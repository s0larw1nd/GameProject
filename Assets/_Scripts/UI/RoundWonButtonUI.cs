using UnityEngine;

public class RoundWonButtonUI : MonoBehaviour
{
    public void Health()
    {
        HeroSystem.Instance.HeroView.Heal();
        gameObject.SetActive(false);
        NewRoundGA newRoundGA = new();
        ActionSystem.Instance.CancelReactions();
        ActionSystem.Instance.Clear();
        ActionSystem.Instance.Perform(newRoundGA);
    }
    
    public void NewCard()
    {
        CardSystem.Instance.AddRandom();
        gameObject.SetActive(false);
        NewRoundGA newRoundGA = new();
        ActionSystem.Instance.CancelReactions();
        ActionSystem.Instance.Clear();
        ActionSystem.Instance.Perform(newRoundGA);
    }
}
