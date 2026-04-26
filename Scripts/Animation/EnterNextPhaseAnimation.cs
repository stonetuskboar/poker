using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnterNextPhaseAnimation:  BasicAnimation
{
    public EnterNextPhaseAnimation()
    {
        actionId = 3;
        animationName = "EnterNextPhase";
    }
    public override void ExecuteAnimation()
    {
        if(gameManager.boss.NowPhase <= 1)
        {
            gameManager.selectPage.Show(0.6f);
        }
        else
        {
            gameManager.PhaseController.BossImage.sprite = gameManager.PhaseController.BossDeadSprite;
            gameManager.boss.BossIcon.gameObject.SetActive(false);
            AudioManager.instance.PlayBGM("happy");
            gameManager.WiningUI.SetCanvasGroupBlockable();
            gameManager.Player.DoDelay(1f, ShowWining);
        }

        SetAnimationTime(0.8f);
    }
    public void ShowWining()
    {
        gameManager.WiningUI.DoAlphaTween(1f, 2f);
    }
}
