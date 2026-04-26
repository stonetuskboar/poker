using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public HandManager HandManager;
    public AnimationManager AnimationManager;
    public int HandCardLimit = 8;
    public List<Card> deckCards = new();
    public List<Card> handCards = new();
    public List<Card> selectCards = new();
    public List<Card> discardCards = new();
    public BasicTip CardHandsTip;
    public ImageTextButton button;
    public Player Player;
    private Vector3 PlayerLocalPosition;
    public Boss boss;
    private Vector3 BossLocalPosition;
    public ImageColorTweenObj FrontImage;
    public ImageColorTweenObj BloodImage;
    public BasicTweenObject BattleTween;
    public BasicTweenObject CardTween;
    public PhaseController PhaseController;
    public SelectPage selectPage;
    public int NowPlayCount = 0;
    public int PlayLimit = 3;
    public TextMeshProUGUI PlayLimitText;
    public int BonusAttack = 0;
    public int BonusBlock = 0;
    public BasicTip PlayerBubble;
    public BasicTip EnemyBubble;
    public BasicUIView WiningUI;
    public void Awake()
    {
        deckCards = new List<Card>();
        for(int i = 6; i <= 14; i++)
        {
            deckCards.Add(new Card (i,Suit.Spades));
            deckCards.Add(new Card(i, Suit.Hearts));
            deckCards.Add(new Card(i, Suit.Clubs));
            deckCards.Add(new Card(i, Suit.Diamonds));
        }
        ShuffleDeck();
        button.SetToHide();
        CardHandsTip.SetToHide();
        BossLocalPosition = boss.transform.localPosition;
        PlayerLocalPosition = Player.transform.localPosition;
        button.PointerClicked += PlayHand;
        DrawCardToLimit();
        PhaseController.ChangeToPhase(0);
        UpdatePlayLimit();

        button.text.text.text = GameDataManager.S_GetText(18);
    }

    public void DrawCardToLimit()
    {
        int drawCount = HandCardLimit - handCards.Count;
        for (int i = 0; i < drawCount; i++)
        {
            AnimationManager.AddBottom(new DrawCardAnimation());
        }
    }

    public Card DrawCardToHand()
    {
        if(deckCards.Count <= 0)
        {
            deckCards.AddRange(discardCards);
            discardCards.Clear();
            ShuffleDeck();
        }
        Card card = deckCards[0];
        deckCards.RemoveAt(0);
        handCards.Add(card);
        return card;
    }

    public void SelectCard(Card card)
    {
        if (selectCards.Count == 0)
        {
            button.Show();
            CardHandsTip.Show();
        }
        selectCards.Add(card);
        JudgeSelectType();
    }
    public void DeselectCard(Card card)
    {
        selectCards.Remove(card);
        JudgeSelectType();
        if (selectCards.Count == 0)
        {
            button.Hide();
            CardHandsTip.Hide();
        }
    }

    public void ClearSelect()
    {
        selectCards.Clear();
        button.Hide();
        CardHandsTip.Hide();
    }
    public bool IfOkToSelect()
    {
        if (selectCards.Count >= 5)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    public void PlayHand()
    {
        if(selectCards.Count <= 0 || AnimationManager.IsExecuting() == true)
        {
            return;
        }
        HandType handType = GetCardsType(selectCards);
        for (int i = 0; i < selectCards.Count; i++)
        {
            handCards.Remove(selectCards[i]);
            discardCards.Add(selectCards[i]);
            AnimationManager.AddBottom(new DiscardCardAnimation(selectCards[i]));
        }
        AnimationManager.AddBottom(new UpdateHandsAnimation());
        ClearSelect();
        switch (handType)
        {
            case HandType.HighCard:
                PlayerGainDefense(5);
                break;
            case HandType.OnePair:
                AnimationManager.AddBottom(new AttackAnimation(10));
                break;
            case HandType.TwoPairs:
                PlayerGainDefense(15);
                break;
            case HandType.ThreeOfAKind:
                AnimationManager.AddBottom(new AttackAnimation(20));
                break;
            case HandType.Straight:
                AnimationManager.AddBottom(new AttackAnimation(15));
                PlayerGainDefense(15);
                break;
            case HandType.FullHouse:
                PlayerGainDefense(25);
                break;
            case HandType.Flush:
                AnimationManager.AddBottom(new AttackAnimation(30));
                break;
            case HandType.FourOfAKind:
                AnimationManager.AddBottom(new AttackAnimation(50));
                break;
            case HandType.StraightFlush:
                AnimationManager.AddBottom(new AttackAnimation(50));
                PlayerGainDefense(50);
                break;
            case HandType.RoyalFlush:
                AnimationManager.AddBottom(new AttackAnimation(100));
                PlayerGainDefense(100);
                break;
        }
        DrawCardToLimit();

        NowPlayCount++;
        UpdatePlayLimit();
        if (NowPlayCount >= PlayLimit)
        {
            NowPlayCount = 0;
            boss.BossAttack();
            AnimationManager.AddBottom(new ChangeBossStateAnimation());
        }

    }
    public void EnterNextPhase()
    {
        NowPlayCount = 0;
        UpdatePlayLimit();
        PhaseController.ChangeToPhase(boss.NowPhase + 1);
    }
    public void UpdatePlayLimit()
    {
        PlayLimitText.text = $"{GameDataManager.S_GetText(0)}<b><color=#ED5656>{(PlayLimit - NowPlayCount)}</color></b>{GameDataManager.S_GetText(1)}";
    }
    public void JudgeSelectType()
    {
        HandType handType = GetCardsType(selectCards);
        CardHandsTip.SetText($"{GameDataManager.S_GetText(2)}{GetHandTypeText(handType)}");
    }
    public HandType GetCardsType(List<Card> cards)
    {
        var rankGroups = cards.GroupBy(c => c.Rank).ToList();

        bool isFlush = IsFlush(cards);

        bool isStraight = IsStraight(cards);


        var counts = rankGroups
            .Select(g => g.Count())
            .OrderByDescending(x => x)
            .ToList();

        if (isFlush && isStraight)
        {
            List<int> royalNeeded = new List<int> { 10, 11, 12, 13, 14 };
            if (royalNeeded.All(r => rankGroups.Any(g => g.Key == r)))
            {
                return HandType.RoyalFlush;
            }
            else
            {
                return HandType.StraightFlush;
            }

        }


        if (counts.Contains(4) == true)
            return HandType.FourOfAKind;

        if (isFlush)
            return HandType.Flush;

        if (counts.Contains(3) && counts.Contains(2))
            return HandType.FullHouse;

        if (isStraight)
            return HandType.Straight;

        if (counts.Contains(3) == true)
            return HandType.ThreeOfAKind;

        if (counts.Count(x => x == 2) >= 2)
            return HandType.TwoPairs;

        if (counts.Contains(2) == true)
            return HandType.OnePair;

        return HandType.HighCard;
    }

    private static bool IsFlush(List<Card> cards)
    {
        if (cards.Count < 5)
            return false;
        return cards.All(c => c.Suit == cards[0].Suit);
    }

    private static bool IsStraight(List<Card> cards)
    {
        if (cards.Count < 5)
            return false;

        var ranks = cards
            .Select(c => c.Rank)
            .Distinct()
            .OrderBy(r => r)
            .ToList();

        // 普通顺子，例如 10 J Q K A
        bool normalStraight = ranks[ranks.Count - 1] - ranks[0] == ranks.Count - 1;

        if (normalStraight && ranks.Count >= 5)
            return true;

        // A 6 7 8 9，小顺子
        bool wheelStraight = ranks.SequenceEqual(new List<int> { 6, 7, 8, 9, 14 });

        return wheelStraight;
    }

    public string GetHandTypeText(HandType handType)
    {
        switch (handType)
        {
            case HandType.HighCard:
                return $"{GameDataManager.S_GetText(3)}，{GameDataManager.S_GetText(13)}{5+ BonusBlock}{GameDataManager.S_GetText(14)}";
            case HandType.OnePair:
                return $"{GameDataManager.S_GetText(4)}，{GameDataManager.S_GetText(15)}{10+ BonusAttack}{GameDataManager.S_GetText(16)}";
            case HandType.TwoPairs:
                return $"{GameDataManager.S_GetText(5)}，{GameDataManager.S_GetText(13)}{15+ BonusBlock}{GameDataManager.S_GetText(14)}";
            case HandType.ThreeOfAKind:
                return $"{GameDataManager.S_GetText(6)}，{GameDataManager.S_GetText(15)}{20+ BonusAttack}{GameDataManager.S_GetText(16)}";
            case HandType.Straight:
                return $"{GameDataManager.S_GetText(7)}，{GameDataManager.S_GetText(15)}{15 + BonusAttack}{GameDataManager.S_GetText(16)}, {GameDataManager.S_GetText(13)}{15 + BonusBlock}{GameDataManager.S_GetText(14)}";
            case HandType.FullHouse:
                return $"{GameDataManager.S_GetText(8)}，{GameDataManager.S_GetText(13)}{25+ BonusBlock}{GameDataManager.S_GetText(14)}";
            case HandType.Flush:
                return $"{GameDataManager.S_GetText(9)}，{GameDataManager.S_GetText(15)}{30+ BonusAttack}{GameDataManager.S_GetText(16)}";
            case HandType.FourOfAKind:
                return $"{GameDataManager.S_GetText(10)}，{GameDataManager.S_GetText(15)}{50+ BonusAttack}{GameDataManager.S_GetText(16)}";
            case HandType.StraightFlush:
                return $"{GameDataManager.S_GetText(11)}，{GameDataManager.S_GetText(15)}{50+ BonusAttack}{GameDataManager.S_GetText(16)}, {GameDataManager.S_GetText(13)}{50+ BonusBlock}{GameDataManager.S_GetText(14)}";
            case HandType.RoyalFlush:
                return $"{GameDataManager.S_GetText(12)}，{GameDataManager.S_GetText(15)}{100+ BonusAttack}{GameDataManager.S_GetText(16)}, {GameDataManager.S_GetText(13)}{100 + BonusBlock}{GameDataManager.S_GetText(14)}";
            default:
                return "";
        }
    }

    public void ShuffleDeck()
    {
        for (int i = deckCards.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            Card temp = deckCards[i];
            deckCards[i] = deckCards[j];
            deckCards[j] = temp;
        }
    }


    public void AttackEnemy(float value)
    {
        boss.BeingAttack(value);
        if (value <= 10)
        {
            boss.SetLocalPosition(BossLocalPosition);
            Vector3 v = UnityEngine.Random.insideUnitCircle.normalized;
            v *= UnityEngine.Random.Range(10, 30);
            boss.DoLocalPositionTween(BossLocalPosition + v,1f,type:EaseType.ShakeDefault);
        }else if (value <= 30)
        {
            boss.SetLocalPosition(BossLocalPosition);
            Vector3 v = UnityEngine.Random.insideUnitCircle.normalized;
            v *= UnityEngine.Random.Range(30, 70);
            boss.GetVibrationData().Set(8,2.5f);
            boss.DoLocalPositionTween(BossLocalPosition + v, 1.5f, type: EaseType.VibrationCustom);
            FrontImage.SetAlpha(32/255f);
            FrontImage.DoAlphaTween(0f, 0.4f);

            Vector3 bV = UnityEngine.Random.insideUnitCircle.normalized;
            bV *= UnityEngine.Random.Range(20, 60);
            BattleTween.DoLocalPositionTween(bV, 0.6f, type: EaseType.ShakeDefault);

            Vector3 cV = UnityEngine.Random.insideUnitCircle.normalized;
            cV *= UnityEngine.Random.Range(20, 60);
            CardTween.DoLocalPositionTween(cV, 0.6f, type: EaseType.ShakeDefault);
        }
        else
        {
            boss.SetLocalPosition(BossLocalPosition);
            Vector3 v = UnityEngine.Random.insideUnitCircle.normalized;
            v *= UnityEngine.Random.Range(50, 100);
            boss.GetVibrationData().Set(10, 2f);
            boss.DoLocalPositionTween(BossLocalPosition + v, 1.5f, type: EaseType.VibrationCustom);
            FrontImage.SetAlpha(128 / 255f);
            FrontImage.DoAlphaTween(0f, 1f);

            Vector3 bV = UnityEngine.Random.insideUnitCircle.normalized;
            bV *= UnityEngine.Random.Range(40, 80);
            BattleTween.GetVibrationData().Set(8, 2.5f);
            BattleTween.DoLocalPositionTween(bV, 0.8f, type: EaseType.VibrationCustom);

            Vector3 cV = UnityEngine.Random.insideUnitCircle.normalized;
            cV *= UnityEngine.Random.Range(40, 80);
            CardTween.GetVibrationData().Set(8, 2.5f);
            CardTween.DoLocalPositionTween(cV, 0.8f, type: EaseType.VibrationCustom);
        }
    }
    public void AttackPlayer(float value)
    {
        Player.BeingAttack(value);
        if (value <= 10)
        {
            Player.SetLocalPosition(PlayerLocalPosition);
            Vector3 v = UnityEngine.Random.insideUnitCircle.normalized;
            v *= UnityEngine.Random.Range(10, 20);
            Player.DoLocalPositionTween(PlayerLocalPosition + v, 0.8f, type: EaseType.ShakeDefault);
            BloodImage.SetAlpha(32 / 255f);
            BloodImage.DoAlphaTween(0f, 0.4f);
        }
        else if (value <= 20)
        {
            Player.SetLocalPosition(PlayerLocalPosition);
            Vector3 v = UnityEngine.Random.insideUnitCircle.normalized;
            v *= UnityEngine.Random.Range(20, 40);
            Player.GetVibrationData().Set(8, 2.5f);
            Player.DoLocalPositionTween(PlayerLocalPosition + v, 1f, type: EaseType.VibrationCustom);
            BloodImage.SetAlpha(64 / 255f);
            BloodImage.DoAlphaTween(0f, 0.6f);

            Vector3 bV = UnityEngine.Random.insideUnitCircle.normalized;
            bV *= UnityEngine.Random.Range(15, 40);
            BattleTween.DoLocalPositionTween(bV, 0.5f, type: EaseType.ShakeDefault);

            Vector3 cV = UnityEngine.Random.insideUnitCircle.normalized;
            cV *= UnityEngine.Random.Range(15, 40);
            CardTween.DoLocalPositionTween(cV, 0.5f, type: EaseType.ShakeDefault);
        }
        else
        {
            Player.SetLocalPosition(PlayerLocalPosition);
            Vector3 v = UnityEngine.Random.insideUnitCircle.normalized;
            v *= UnityEngine.Random.Range(30, 60);
            Player.GetVibrationData().Set(10, 2f);
            Player.DoLocalPositionTween(PlayerLocalPosition + v, 1.2f, type: EaseType.VibrationCustom);
            BloodImage.SetAlpha(128 / 255f);
            BloodImage.DoAlphaTween(0f, 1f);

            Vector3 bV = UnityEngine.Random.insideUnitCircle.normalized;
            bV *= UnityEngine.Random.Range(30, 60);
            BattleTween.GetVibrationData().Set(8, 2.5f);
            BattleTween.DoLocalPositionTween(bV, 0.8f, type: EaseType.VibrationCustom);

            Vector3 cV = UnityEngine.Random.insideUnitCircle.normalized;
            cV *= UnityEngine.Random.Range(30, 60);
            CardTween.GetVibrationData().Set(8, 2.5f);
            CardTween.DoLocalPositionTween(cV, 0.8f, type: EaseType.VibrationCustom);
        }
    }

    public void PlayerGainDefense(float value)
    {
        value += BonusBlock;
        AnimationManager.AddBottom(new PlayerGainDefenseAnimation(value));
    }
}


public enum HandType
{
    HighCard,
    OnePair,
    TwoPairs,
    ThreeOfAKind,
    Straight,
    FullHouse,
    Flush,
    FourOfAKind,
    StraightFlush,
    RoyalFlush
}