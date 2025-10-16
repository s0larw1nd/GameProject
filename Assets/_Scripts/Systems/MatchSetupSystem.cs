using System;
using System.Collections.Generic;
using UnityEngine;

public class MatchSetupSystem : Singleton<MatchSetupSystem>
{
    [SerializeField] private HeroData heroData;
    [SerializeField] private List<EnemyData> enemyDatas;
    public void GameStart()
    {
        HeroSystem.Instance.Setup(heroData);

        List<EnemyData> enemiesToSpawn = new();
        for (int i = 0; i < Math.Min(6, RoundSystem.Instance.rounds+1); i++)
        {
            int choice = UnityEngine.Random.Range(0,enemyDatas.Count);
            enemiesToSpawn.Add(enemyDatas[choice]);
        }
        EnemySystem.Instance.Setup(enemiesToSpawn);
        CardSystem.Instance.Setup(heroData.Deck);
        DrawCardsGA drawCardsGA = new(5);
        ActionSystem.Instance.Perform(drawCardsGA);
    }

    public void GameRestart()
    {
        Time.timeScale = 1f;

        HeroSystem.Instance.Setup(heroData);

        EnemySystem.Instance.RemoveAllEnemies();
        List<EnemyData> enemiesToSpawn = new();
        for (int i = 0; i < Math.Min(6, RoundSystem.Instance.rounds+1); i++)
        {
            int choice = UnityEngine.Random.Range(0,enemyDatas.Count);
            enemiesToSpawn.Add(enemyDatas[choice]);
        }
        EnemySystem.Instance.Setup(enemiesToSpawn);
        
        ActionSystem.Instance.ResumeReactions();

        CardSystem.Instance.Down(true);
        CardSystem.Instance.Setup(heroData.Deck);
    }

    public void NewRound()
    {
        Time.timeScale = 1f;

        List<EnemyData> enemiesToSpawn = new();
        for (int i = 0; i < Math.Min(6, RoundSystem.Instance.rounds+1); i++)
        {
            int choice = UnityEngine.Random.Range(0, enemyDatas.Count);
            enemiesToSpawn.Add(enemyDatas[choice]);
        }
        EnemySystem.Instance.Setup(enemiesToSpawn, 1 + ((RoundSystem.Instance.rounds + 1) / 50.0));

        ActionSystem.Instance.ResumeReactions();

        CardSystem.Instance.Down();
        CardSystem.Instance.SetupFromCards();
    }
}
