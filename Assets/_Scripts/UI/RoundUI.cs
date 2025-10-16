using TMPro;
using UnityEngine;

public class RoundsUI : MonoBehaviour
{
    [SerializeField] private TMP_Text rounds;
    public void UpdateRoundsCount(int currentRounds)
    {
        rounds.text = currentRounds.ToString();
    }
}
