using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ImageTextButton : BasicPressableButton
{
    public ImageColorTweenObj image;
    public TextColorTweenObj text;
    public override void ChangeStateToIdle()
    {
        base.ChangeStateToIdle();
        image.NormalTween(normalTime);
        text.NormalTween(normalTime);
    }
    public void ImmediatelySetStateToIdle()
    {
        state = State.idle;
        if (HoverSize != Vector2.one)
        {
            SetSize(OgSize);
        }
        image.SetToNormal();
        text.SetToNormal();
    }
    public override void ChangeStateToHover()
    {
        base.ChangeStateToHover();
        image.HoverTween(hoverTime);
        text.HoverTween(hoverTime);
    }
    public void ImmediatelySetStateToHover()
    {
        state = State.hover;
        if (HoverSize != Vector2.one)
        {
            SetSize(HoverSize * OgSize);
        }
        image.SetToHover();
        text.SetToHover();
    }
    public override void ChangeStateToSelected()
    {
        base.ChangeStateToSelected();
        image.HoverTween(hoverTime);
        text.HoverTween(hoverTime);
    }
    public void ImmediatelySetStateToSelected()
    {
        state = State.selected;
        if (HoverSize != Vector2.one)
        {
            SetSize(HoverSize * OgSize);
        }
        image.SetToHover();
        text.SetToHover();
    }
}
