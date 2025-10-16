using UnityEngine;
using TMPro;
using System;

public class DrawPileButtonUI : MonoBehaviour
{
    [SerializeField] public GameObject cardContainer;
    [SerializeField] public TMP_Text textWindow;
    private bool isActive = false;
    public void OnClick()
    {
        isActive = !isActive;
        cardContainer.SetActive(isActive);

        if (isActive)
        {
            String txt = "";
            foreach (var card in CardSystem.Instance.drawPile)
            {
                txt += $"{card.Title}({card.Mana}): {card.Description}\n";
            }
            textWindow.text = txt;
        }
    }
}
