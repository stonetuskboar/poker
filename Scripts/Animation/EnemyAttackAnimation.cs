using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackAnimation : BasicAnimation
{

    float attackValue = 0;
    public EnemyAttackAnimation(float value)
    {
        actionId = 1;
        animationName = "EnemyAttack";
        attackValue = value;
    }
    public override void ExecuteAnimation()
    {
        AudioManager.instance.playSfxSound("enemyAttack");
        gameManager.AttackPlayer(attackValue);
        SetAnimationTime(0.1f);
    }
}
