using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeBossStateAnimation : BasicAnimation
{
    public ChangeBossStateAnimation()
    {
        actionId = 4;
        animationName = "ChangeStateAnimation";
    }
    public override void ExecuteAnimation()
    {
        gameManager.boss.ChangeState();
        gameManager.Player.ClearDefense();
        gameManager.UpdatePlayLimit();
        SetAnimationTime(0.4f);
    }

}

