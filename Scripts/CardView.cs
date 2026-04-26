
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardView : BasicUIView,IPointerEnterHandler,IPointerExitHandler, IPointerClickHandler
{
    private HandManager handManager;
    public Image NumberImage;
    public Image SuitImage;
    public Image CardFrontImage;
    public float hoverTime = 0.2f;
    public float IdleTime = 0.15f;
    public enum State
    {
        Uninteractable,
        Idle,
        Hover,
        Selected,
    }
    [SerializeField]
    private State state = State.Uninteractable;
    private Card card;
    public void SetManager(HandManager handManager)
    {
        this.handManager = handManager;
    }

    public void SetCard(Card card)
    {
        this.card = card;
        NumberImage.sprite = handManager.GetNumberSprite(card.Rank);
        CardFrontImage.sprite = handManager.GetCardSprite(card.Rank);
        SuitImage.sprite = handManager.GetSuitSprite(card.Suit);
    }

    public void SetStateToIdle()
    {
        state = State.Idle;
        DoLocalScaleTween(Vector3.one, IdleTime);
        DoLocalRotationTween(handManager.GetUpdatedCardUILocalRotation(this), IdleTime);
        DoLocalPositionTween(handManager.GetUpdatedCardUILocalPosition(this), IdleTime * 1.5f, type: EaseType.EaseOutBack);
    }
    public void SetStateToHover()
    {
        state = State.Hover;
        DoLocalScaleTween(Vector3.one * 1.1f, hoverTime);
        DoLocalRotationTween(handManager.GetUpdatedCardUILocalRotation(this), hoverTime);
        DoLocalPositionTween(handManager.GetUpdatedCardUILocalPosition(this)+ Vector3.up * 30, hoverTime * 1.5f, type: EaseType.EaseOutBack);
    }

    public void SetStateToSelect()
    {
        state = State.Selected;
        DoLocalScaleTween(Vector3.one * 1.15f, hoverTime);
        DoLocalRotationTween(handManager.GetUpdatedCardUILocalRotation(this), hoverTime);
        DoLocalPositionTween(handManager.GetUpdatedCardUILocalPosition(this) + Vector3.up * 65, hoverTime * 1.5f, type: EaseType.EaseOutBack);
    }
    public void DelayedSetStateToIdle()
    {
        if (this != null)
        {
            SetStateToIdle();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if(state == State.Idle)
        {
            SetStateToHover();
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (state == State.Hover)
        {
            SetStateToIdle();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (state != State.Uninteractable && state != State.Selected)
        {
            if ((handManager.gameManager.IfOkToSelect() == true))
            {
                AudioManager.instance.playSfxSound("select");
                handManager.gameManager.SelectCard(card);
                SetStateToSelect();
            }
            else
            {
                AudioManager.instance.playSfxSound("unselect");
                handManager.tip.ShowThenHide(Camera.main.ScreenToWorldPoint(eventData.position), GameDataManager.S_GetText(17),0.3f,1.2f);
            }
        }
        else if(state == State.Selected)
        {
            AudioManager.instance.playSfxSound("unselect");
            SetStateToHover();
            handManager.gameManager.DeselectCard(card);
        }
    }

    public Card GetCard()
    {
        return card;
    }
}
