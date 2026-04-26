using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Card
{
    //短牌 其中 11=J, 12=Q, 13=K, 14=A
    public int Rank;
    public Suit Suit;

    public Card(int rank, Suit suit)
    {
        Rank = rank;
        Suit = suit;
    }

    public string GetCardText()
    {
        string rankText;
        switch (Rank)
        {
            case 11:
                rankText = "J";
                break;
            case 12:
                rankText = "Q";
                break;
            case 13:
                rankText = "K";
                break;
            case 14:
                rankText = "A";
                break;
            default:
                rankText = Rank.ToString();
                break;
        }
        string suitText;
        switch (Suit)
        {
            case Suit.Spades:
                suitText = "黑桃";
                break;
            case Suit.Hearts:
                suitText = "红心";
                break;
            case Suit.Clubs:
                suitText = "梅花";
                break;
            case Suit.Diamonds:
                suitText = "方片";
                break;
            default:
                suitText = "";
                break;
        }
        return $"{suitText}{rankText}";
    }
}

public enum Suit
{
    Spades,
    Hearts,
    Clubs,
    Diamonds
}