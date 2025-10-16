using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoundSystem : Singleton<RoundSystem>
{
    [SerializeField] GameObject gameOverWindow;
    [SerializeField] GameObject roundWonWindow;
    [SerializeField] private RoundsUI roundUI;
    public int rounds = 0;
    void Start()
    {
        MatchSetupSystem.Instance.GameStart();
    }

    void OnEnable()
    {
        ActionSystem.AttachPerformer<RoundEndGA>(RoundEndPerformer);
        ActionSystem.AttachPerformer<KillHeroGA>(KillHeroPerformer);
        ActionSystem.AttachPerformer<RestartGameGA>(RestartGamePerformer);
        ActionSystem.AttachPerformer<NewRoundGA>(NewRoundPerformer);
    }

    void OnDisable()
    {
        ActionSystem.DetachPerformer<RoundEndGA>();
        ActionSystem.DetachPerformer<KillHeroGA>();
        ActionSystem.DetachPerformer<RestartGameGA>();
        ActionSystem.DetachPerformer<NewRoundGA>();
    }

    private IEnumerator RoundEndPerformer(RoundEndGA roundEndGA)
    {
        rounds += 1;
        Time.timeScale = 0f;
        roundWonWindow.SetActive(true);
        roundWonWindow.transform.SetAsLastSibling();
        yield return null;
    }

    private IEnumerator NewRoundPerformer(NewRoundGA roundEndGA)
    {
        MatchSetupSystem.Instance.NewRound();
        yield return null;
    }

    private IEnumerator KillHeroPerformer(KillHeroGA killHeroGA)
    {
        Time.timeScale = 0f;
        roundUI.UpdateRoundsCount(rounds);
        gameOverWindow.SetActive(true);
        gameOverWindow.transform.SetAsLastSibling();
        yield return null;
    }
    
    private IEnumerator RestartGamePerformer(RestartGameGA restartGameGA)
    {
        rounds = 0;
        MatchSetupSystem.Instance.GameRestart();
        yield return null;
    }
}