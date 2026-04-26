using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectPage : BasicUIView
{
    public List<SelectUI> selectUIs;
    public GameManager manager;
    public List<Sprite> iconSprite;
    public List<int> describeTextId;


    protected override void Awake()
    {
        base.Awake();
        selectUIs[0].PointerClicked += SelectFirst;
        selectUIs[1].PointerClicked += SelectSecond;
        selectUIs[2].PointerClicked += SelectThird;
        SetCanvasGroupAlpha(0f);
        SetCanvasGroupUnblock();
        for(int i = 0; i < selectUIs.Count; i++)
        {
            Vector3 p = selectUIs[i].transform.localPosition;
            p.y = -1000f;
            selectUIs[i].SetLocalPosition(p);
        }

    }

    public void Show(float time)
    {
        AudioManager.instance.playSfxSound("levelUp");
        DoAlphaTween(1f, time);
        SetCanvasGroupBlockable();

        List<int> result = new List<int>();

        while (result.Count < selectUIs.Count)
        {
            int num = Random.Range(0, 6); // 0~5
            if (!result.Contains(num))
            {
                result.Add(num);
            }
        }

        for (int i = 0; i < selectUIs.Count; i++)
        {
            selectUIs[i].index = result[i];
            selectUIs[i].icon.sprite = iconSprite[result[i]];
            selectUIs[i].describe.text = GameDataManager.S_GetText(describeTextId[result[i]]);
            Vector3 p = selectUIs[i].transform.localPosition;
            p.y = 0f;
            int index = i;
            selectUIs[i].DoDelay(0.15f * i, callBack: () => { selectUIs[index].DoLocalPositionTween(p, 0.4f,type:EaseType.M3Spring); } );
        }
    }

    public void UnShow()
    {
        manager.EnterNextPhase();
        for (int i = 0; i < selectUIs.Count; i++)
        {
            Vector3 p = selectUIs[i].transform.localPosition;
            p.y = -1000f;
            int index = i;
            selectUIs[i].DoDelay(0.15f * i, callBack: () => { selectUIs[index].DoLocalPositionTween(p, 0.4f, type:EaseType.EaseInBack); });
        }
        selectUIs[0].DoDelay(0.15f * selectUIs.Count, callBack: Hide);
    }

    public void Hide()
    {
        DoAlphaTween(0f, 0.3f);
        SetCanvasGroupUnblock();
        int playerBubbleText = 0;
        int enemyBubbleText = 0;
        if (manager.boss.NowPhase == 1)
        {
            playerBubbleText = 26;
            enemyBubbleText = 25;
        }
        else
        {
            playerBubbleText = 28;
            enemyBubbleText = 27;
        }
        manager.EnemyBubble.ShowThenHide(GameDataManager.S_GetText(enemyBubbleText), showTweenTime: 0.3f, 8f);
        manager.PlayerBubble.DoDelay(1f, () => { manager.PlayerBubble.ShowThenHide(GameDataManager.S_GetText(playerBubbleText), 0.3f, 8.5f); });
    }
    public void SelectFirst()
    {
        SelectIndex(selectUIs[0].index);
        UnShow();
    }

    public void SelectSecond()
    {
        SelectIndex(selectUIs[1].index);
        UnShow();
    }

    public void SelectThird()
    {
        SelectIndex(selectUIs[2].index);
        UnShow();
    }



    public void SelectIndex(int index)
    {
        AudioManager.instance.playSfxSound("getReward");
        if (index == 0)
        {
            manager.HandCardLimit++;
            manager.DrawCardToLimit();
        }
        else if (index == 1)
        {
            manager.Player.MaxHealth += 50;
            manager.Player.health += 50;
            manager.Player.UpdateLife();
        }
        else if (index == 2)
        {
            manager.Player.MaxHealth -= 30;
            manager.Player.health -= 30;
            if(manager.Player.health <= 0)
            {
                manager.Player.health = 1;
            }
            manager.Player.UpdateLife();
            manager.PlayLimit++;
            manager.UpdatePlayLimit();
        }
        else if (index == 3)
        {
            manager.BonusAttack += 5;
        }
        else if (index == 4)
        {
            manager.BonusBlock += 5;
        }
        else if (index == 5)
        {
            manager.PlayLimit--;
            manager.BonusAttack += 10;
            manager.BonusBlock += 10;
            manager.UpdatePlayLimit();
        }
    }
}
