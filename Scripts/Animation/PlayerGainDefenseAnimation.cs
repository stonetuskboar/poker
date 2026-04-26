using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class PlayerGainDefenseAnimation : BasicAnimation
{
    float value;
    public PlayerGainDefenseAnimation(float value)
    {
        this.value = value;
        actionId = 5;
        animationName = "PlayerGainDefenseAnimation";
    }
    public override void ExecuteAnimation()
    {
        AudioManager.instance.playSfxSound("defense");
        gameManager.Player.Defense += value;
        gameManager.Player.UpdateLife();
        SetAnimationTime(0.1f);
    }

}