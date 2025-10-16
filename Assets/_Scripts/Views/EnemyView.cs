using System;
using TMPro;
using UnityEngine;

public class EnemyView : CombatantView
{
    [SerializeField] private TMP_Text attackText;
    public int AttackPower { get; set; }
    public void Setup(EnemyData enemyData, double multiplier)
    {
        AttackPower = (int)Math.Ceiling(enemyData.AttackPower * multiplier);
        UpdateAttackText();
        SetupBase((int)Math.Ceiling(enemyData.Health * multiplier), enemyData.Image);
    }
    private void UpdateAttackText()
    {
        attackText.text = "ATK: " + AttackPower;
    }
}
