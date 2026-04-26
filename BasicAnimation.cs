using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class BasicAnimation
{
    public int actionId;
    public string animationName ="Basic";

    protected GameManager gameManager;
    //时间小于等于0是个特殊状态
    protected float animationTime = -1f;


    public virtual void ExecuteAnimation()
    {

    }

    protected void SetAnimationTime(float time)
    {
        animationTime = time;
    }
    public float GetAnimationTime()
    {
        return animationTime;
    }

    public void SetBattleManager(GameManager gameManager)
    {
        this.gameManager = gameManager;
    }
}
