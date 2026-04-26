using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : BasicUIView
{
    public GameManager Manager;
    public ImageColorTweenObj LifeBar;
    public TextMeshProUGUI LifeText;
    public float Defense = 0;
    public float health = 100;
    public float MaxHealth = 100;
    public Image PlayerImage;
    public Sprite DeadSprite;
    public List<Sprite> IdleSprite;
    public List<Sprite> AttackSprite;
    public List<Sprite> BeingAttackSprite;
    public void Start()
    {
        UpdateLife();
    }

    public void BeingAttack(float value)
    {
        if (value <= Defense)
        {
            Defense -= value;
            SetLifeText();
            LifeBar.SetToHover();
            LifeBar.NormalTween(0.4f);
        }
        else
        {
            Defense = 0;
            value -= Defense;
            health -= value;
            PlayerImage.sprite = BeingAttackSprite[Manager.boss.NowPhase];
            if (health <= 0)
            {
                health = 0;
                PlayerImage.sprite = DeadSprite;
                LifeBar.DoDelay(0.6f, () => { SceneManager.LoadScene("GameScene"); });
            }
            LifeBar.SetToHover();
            LifeBar.NormalTween(0.7f);
            LifeBar.DoFillAmountTween(health / MaxHealth, 0.6f);
            SetLifeText();
            LifeBar.DoDelay(0.4f, BackToIdle);
        }
    }
    public void UpdateLife()
    {
        LifeBar.SetFillAmount(health / MaxHealth);
        SetLifeText();
    }
    public void SwitchToAttack()
    {
        PlayerImage.sprite = AttackSprite[Manager.boss.NowPhase];
    }
    public void BackToIdle()
    {
        PlayerImage.sprite = IdleSprite[Manager.boss.NowPhase];
    }
    public void SetLifeText()
    {
        if (Defense > 0)
        {
            LifeText.text = $"{health}/{MaxHealth}  <color=#37BFFF>{Defense}🛡</color>";
        }
        else
        {
            LifeText.text = $"{health}/{MaxHealth}";
        }
    }
    public void ClearDefense()
    {
        Defense = 0;
        SetLifeText();
    }
}

