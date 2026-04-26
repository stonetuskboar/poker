using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateHandsAnimation : BasicAnimation
{
    public UpdateHandsAnimation()
    {
        actionId = 2;
        animationName = "UpdateHandsAnimation";
    }

    public override void ExecuteAnimation()
    {
        HandManager handManager = gameManager.HandManager;
        handManager.UpdateHandVisuals();
        SetAnimationTime(0.2f);
    }
}
