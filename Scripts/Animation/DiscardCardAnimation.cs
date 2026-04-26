using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiscardCardAnimation : BasicAnimation
{
    public float riseTime = 0.3f;
    public float FadingTime = 0.2f;
    public Card card;
    public DiscardCardAnimation(Card card)
    {
        actionId = 2;
        this.card = card;
        animationName = "DiscardCard";
    }
    public override void ExecuteAnimation()
    {
        HandManager handManager = gameManager.HandManager;
        CardView view = handManager.GetCardUI(card);
        handManager.RemoveCardUI(card);
        view.DoLocalRotationTween(Quaternion.identity, riseTime, type: EaseType.EaseOutBack);
        view.DoLocalPositionTween(view.transform.localPosition + new Vector3(0, 120, 0), riseTime
            , () =>
            {
                view.DoAlphaTween(0f, FadingTime);
                view.DoDelay(FadingTime, view.DestroySelf);
            });
        SetAnimationTime(0.1f);
    }
}
