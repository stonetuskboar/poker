using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectUI : BasicPressableButton
{
    public int index;
    public Image Back;
    public Image icon;
    public TextMeshProUGUI describe;

    public void Start()
    {
        Back.alphaHitTestMinimumThreshold = 0.1f;
    }
    public override void ChangeStateToIdle()
    {
        state = State.idle;
        if (HoverSize != Vector2.one)
        {
            DoLocalScaleTween(Vector3.one, normalTime + 0.1f, type: EaseType.M3Spring);
        }
    }
    public override void ChangeStateToHover()
    {
        state = State.hover;
        if (HoverSize != Vector2.one)
        {
            DoLocalScaleTween(Vector3.one*HoverSize, hoverTime + 0.1f, type: EaseType.M3Spring);
        }
    }
    public override void ChangeStateToSelected()
    {
        state = State.selected;
        if (HoverSize != Vector2.one)
        {
            DoLocalScaleTween(Vector3.one, normalTime + 0.1f, type: EaseType.M3Spring);
        }
    }
    public override void ChangeStateToDisable()
    {
        state = State.disable;
        if (GetCanvasGroup() != null)
        {
            DoAlphaTween(0.5f, normalTime);
        }
        if (HoverSize != Vector2.one)
        {
            DoLocalScaleTween(Vector3.one, normalTime + 0.1f, type: EaseType.M3Spring);
        }
    }
}
