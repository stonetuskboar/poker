using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackAnimation : BasicAnimation
{
    float attackValue = 0;
    public bool IsEnmeySelf = false;
    public AttackAnimation(float value)
    {   
        actionId = 1;
        animationName = "Attack";
        attackValue = value;
    }
    public override void ExecuteAnimation()
    {
        int rand = Random.Range(1, 4);
        AudioManager.instance.playSfxSound("hit" + rand);
        if (IsEnmeySelf == false)
        {
            attackValue += gameManager.BonusAttack;
            gameManager.Player.SwitchToAttack();
            gameManager.Player.LifeBar.DoDelay(0.6f, gameManager.Player.BackToIdle);
        }
        gameManager.AttackEnemy(attackValue);
        SetAnimationTime(0.6f);
    }
}
