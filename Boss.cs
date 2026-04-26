using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Boss : BasicUIView
{
    public GameManager Manager;
    public ImageColorTweenObj LifeBar;
    public TextMeshProUGUI LifeText;
    public BossIcon BossIcon;
    public float Defense = 0;
    public float health = 100;
    public float MaxHealth = 100;
    public bool IsAttack = false;
    public float AttackValue = 0;
    public int NowPhase = 0;
    public float ReadyToAddDefenseValue = 0;
    public void Start()
    {
        UpdateLife();
        ChangeState();
    }

    public void BeingAttack(float value)
    {
        if(value <= Defense)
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
            if (health <= 0)
            {
                health = 0;
                Manager.AnimationManager.AddBottom(new EnterNextPhaseAnimation());
            }
           
            LifeBar.SetToHover();
            LifeBar.NormalTween(0.7f);
            LifeBar.DoFillAmountTween(health / MaxHealth, 0.6f);
            SetLifeText();
        }
    }
    public void UpdateLife()
    {
        LifeBar.SetFillAmount(health / MaxHealth);
        SetLifeText();
    }
    public void SetLifeText()
    {
        if (Defense > 0)
        {
            LifeText.text = $"<color=#37BFFF>{Defense}🛡</color> {health}/{MaxHealth}";
        }
        else
        {
            LifeText.text = $"{health}/{MaxHealth}";
        }
    }
    public void BossAttack()
    {
        if (AttackValue > 0)
        {
            Manager.AnimationManager.AddBottom(new EnemyAttackAnimation(AttackValue));
        }
    }

    public void ChangeState()
    {
        if (NowPhase == 0)
        {
            if (IsAttack == false)
            {
                IsAttack = true;
                AttackValue = Random.Range(5, 15);
                Defense = ReadyToAddDefenseValue;
                if (Defense > 0) {
                    AudioManager.instance.playSfxSound("defense");
                }
                BossIcon.SetAttack(AttackValue);
            }
            else
            {
                IsAttack = false;
                AttackValue = 0;
                Defense = 0;
                ReadyToAddDefenseValue = Random.Range(5, 20);
                BossIcon.SetDefense(ReadyToAddDefenseValue);
            }
            SetLifeText();
        }
        else if (NowPhase == 1)
        {
            if (IsAttack == false)
            {
                IsAttack = true;
                AttackValue = Random.Range(10, 25);
                Defense = ReadyToAddDefenseValue;
                BossIcon.SetAttack(AttackValue);
            }
            else
            {
                IsAttack = false;
                AttackValue = 0;
                Defense = 0;
                ReadyToAddDefenseValue = Random.Range(15, 30);
                BossIcon.SetDefense(ReadyToAddDefenseValue);
            }
            SetLifeText();
        }
        else
        {
            IsAttack = true;
            AttackValue = Random.Range(25, 40);
            Defense = 0;
            BossIcon.SetAttack(AttackValue);
            SetLifeText();
            AttackAnimation attackAnimation = new AttackAnimation(10);
            attackAnimation.IsEnmeySelf = true;
            Manager.AnimationManager.AddBottom(attackAnimation);
        }
    }


}
