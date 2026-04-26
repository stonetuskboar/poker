using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrawCardAnimation : BasicAnimation
{
      public DrawCardAnimation()
    {
        actionId = 1;
        animationName = "DrawCard";
    }
    public override void ExecuteAnimation()
    {
        HandManager handManager = gameManager.HandManager;
        Card card = gameManager.DrawCardToHand();
        CardView view = handManager.CreateCardUI(card);
        handManager.AddCardUI(view);
        handManager.UpdateHandVisuals(view.DelayedSetStateToIdle);
        SetAnimationTime(0.15f);
    }
}
