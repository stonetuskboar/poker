
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// 对玩家手牌的UI进行管理，包括手牌的展示，抽卡
/// </summary>
public class HandManager : MonoBehaviour
{
    public GameObject cardUIPrefab;
    public RectTransform HandRectTransform;
    public RectTransform CreateArea;
    public float fanSpread = 3f;
    public float cardHorizontalSpacing = 80f;
    public float cardVerticalSpacing = 7f;

    public float SlidingTime = 0.4f;
    protected int AllTimeCardsCount = 0;
    public List<CardView> cardsInHand = new ();
    public GameManager gameManager;
    public BasicTip tip;
    public List<Sprite> NumberSprite;
    public List<Sprite> SuitSprite;
    public List<Sprite> CardSprite;
    public void Init()
    {
        float width = HandRectTransform.rect.width;
        cardHorizontalSpacing = width / 1520 * cardHorizontalSpacing;
    }

    public int AddCardUI(CardView cardUI)
    {
        cardUI.SetManager(this);
        cardsInHand.Add(cardUI);
        return cardsInHand.Count;
    }


    public Vector3 GetAirPosition()
    {
        return HandRectTransform.position + 200 * Vector3.up;
    }
    /// <summary>
    /// 这里和fieldCardManager的不同在于，这里是从世界坐标创建的
    /// </summary>
    /// <param name="card"></param>
    /// <param name="worldPosition"></param>
    /// <returns></returns>
    public virtual CardView CreateCardUI(Card card)
    {
        GameObject obj = Instantiate(cardUIPrefab, CreateArea.transform.position, Quaternion.identity, this.HandRectTransform);
        AllTimeCardsCount++;
        obj.name = obj.name.Replace("(Clone)", AllTimeCardsCount.ToString());
        CardView cardUI = obj.GetComponent<CardView>();
        cardUI.SetManager(this);
        cardUI.SetCard(card);
        return cardUI;
    }
    public void ShowByDrawAnimation(CardView cardView, float ScalingTime, float MovingTime)
    {
        cardView.transform.localScale = Vector3.one * 1.2f;
        cardView.DoLocalScaleTween(Vector3.one, ScalingTime);
        cardView.DoPositionTween(cardView.transform.position + new Vector3(-240, 280, 0), MovingTime);
    }
    public CardView RemoveCardUI(Card card)
    {
        for (int i = 0; i < cardsInHand.Count; i++)
        {
            if (cardsInHand[i].GetCard() == card)
            {
                CardView cardView = cardsInHand[i];
                cardsInHand.RemoveAt(i);
                return cardView;
            }
        }
        return null;
    }
    public void RemoveCardUI(CardView card)
    {
        cardsInHand.Remove(card);
    }
    public CardView GetCardUI(Card card)
    {
        for (int i = 0; i < cardsInHand.Count; i++)
        {
            if (cardsInHand[i].GetCard() == card)
            {
                CardView cardView = cardsInHand[i];
                return cardView;
            }
        }
        return null;
    }

    public void UpdateHandVisuals()
    {
        UpdateHandVisuals(null);
    }
    public void UpdateHandVisuals(Action CallBack)
    {
        if (cardsInHand.Count <= 0)
        {
            return;
        }
        float time = SlidingTime;
        DoDelay(time, CallBack);

        cardsInHand.Sort((x, y) => y.GetCard().Rank.CompareTo(x.GetCard().Rank));

        for (int i = 0; i < cardsInHand.Count; i++)
        {
            UpdateCardUI(cardsInHand[i], i, time);
        }
    }

    public void UpdateCardUI(CardView cardView, Action CallBack = null)
    {
        float time = SlidingTime;
        UpdateCardUI(cardView, time, CallBack);
    }
    public void UpdateCardUI(CardView cardView, float time, Action CallBack = null)
    {
        int index = FindIndexByCardUI(cardView);
        if (index >= 0)
        {
            UpdateCardUI(cardView, index, time, CallBack);
        }
    }
    public void UpdateCardUI(CardView cardView, int index, float slidingTime, Action CallBack = null)
    {
        cardView.transform.SetSiblingIndex(index);
        cardView.DoLocalScaleTween(Vector3.one, slidingTime);
        cardView.DoLocalRotationTween(GetUpdatedCardUILocalRotation(index), slidingTime);
        cardView.DoLocalPositionTween(GetUpdatedCardUILocalPosition(index), slidingTime * 1.5f, type: EaseType.EaseOutBack);
        cardView.DoDelay(slidingTime, CallBack);
    }

    public void SetCardIndex(CardView cardView)
    {
        int index = FindIndexByCardUI(cardView);
        cardView.transform.SetSiblingIndex(index);
    }

    public float GetHorizontalBulkyRelief()//当手牌大于6，这个数会小于2，缓解卡牌太多的情况
    {
        if (cardsInHand.Count <= 6)
        {
            return 2f;
        }
        else if (cardsInHand.Count <= 12)
        {
            return Mathf.Pow(20f / cardsInHand.Count, 0.6f);  // 16
        }
        else
        {
            return Mathf.Pow(18f / cardsInHand.Count, 0.8f);
        }
    }
    public float GetSpanBulkyRelief()//当手牌大于10，这个数会小于1，缓解卡牌太多的情况
    {
        if (cardsInHand.Count <= 6)
        {
            return 0;
        }
        else if (cardsInHand.Count <= 11)
        {

            return Mathf.Pow(3f / cardsInHand.Count, 0.5f);
        }
        else
        {
            return Mathf.Pow(5f / cardsInHand.Count, 0.8f);
        }
    }

    public int FindIndexByCardUI(CardView cardView)
    {
        for (int i = 0; i < cardsInHand.Count; i++)
        {
            if (cardsInHand[i] == cardView)
                return i;
        }
        return -1;
    }
    public Vector3 GetUpdatedCardUILocalPosition(CardView cardView)
    {
        int index = FindIndexByCardUI(cardView);
        if (index < 0)
        {
            return cardView.transform.localPosition;
        }
        else
        {
            return GetUpdatedCardUILocalPosition(index);
        }
    }

    public Vector3 GetUpdatedCardUILocalPosition(int index)
    {
        float normalisedPosition = (index - (cardsInHand.Count - 1) / 2f); //   -2, -1, 0, 1, 2

        float horizontalSpacing = GetHorizontalBulkyRelief() * cardHorizontalSpacing * normalisedPosition;
        float verticalSpacing;

        if (cardsInHand.Count <= 4)
        {
            verticalSpacing = 0f;
        }
        else             //sin曲线方程，中间最高，两边最低
        {
            verticalSpacing = GetSpanBulkyRelief() * cardsInHand.Count * cardVerticalSpacing
            * (-0.4f + Mathf.Sin(index / ((float)cardsInHand.Count - 1) * Mathf.PI));
        }
        return new Vector3(horizontalSpacing, verticalSpacing, 0);
    }
    public Vector3 GetUpdatedCardUILocalRotation(CardView cardView)
    {
        int index = FindIndexByCardUI(cardView);
        if (index < 0)
        {
            return cardView.transform.localPosition;
        }
        else
        {
            return GetUpdatedCardUILocalRotation(index);
        }
    }

    public virtual Vector3 GetUpdatedCardUILocalRotation(int index)
    {
        float normalisedPosition = index - (cardsInHand.Count - 1) / 2f; //   -2, -1, 0, 1, 2
        float rotationAngel;

        if (cardsInHand.Count <= 4)
        {
            rotationAngel = 0f;
        }
        else             //sin曲线方程，中间最高，两边最低
        {
            rotationAngel = GetSpanBulkyRelief() * fanSpread * -normalisedPosition;
        }
        return new Vector3(0, 0, rotationAngel);
    }
    public void DoDelay(float time, Action callBack = null)
    {
        StartCoroutine(Delay(time, callBack));
    }
    IEnumerator Delay(float time, Action callback)
    {
        yield return new WaitForSeconds(time);
        callback?.Invoke();
    }

    public Sprite GetNumberSprite(int rank)
    {
        return NumberSprite[rank - 6];
    }
    public Sprite GetCardSprite(int rank)
    {
        return CardSprite[rank - 6];
    }

    public Sprite GetSuitSprite(Suit suit)
    {
        if(suit == Suit.Spades)
        {
            return SuitSprite[0];
        }
        else if (suit == Suit.Hearts)
        {
            return SuitSprite[1];
        }
        else if (suit == Suit.Clubs)
        {
            return SuitSprite[2];
        }
        else
        {
            return SuitSprite[3];
        }
    }

}
