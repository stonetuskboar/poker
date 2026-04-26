using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 动画list是队列，需要先进先出，getTop是出，AddBottom是进
/// </summary>
[System.Serializable]
public class AnimationManager:MonoBehaviour
{
    public GameManager gameManager;
    [SerializeField]
    protected List<BasicAnimation> animations = new();
    protected float TimeCount = 0f;
    public BasicAnimation NowAnimation = null;
    public event Action ExecuteFinished; // 动画队列清空时的回调
    public void Update()
    {
        if(IsExecuting() == false)
        {
            return;
        }
        TimeCount += Time.deltaTime;

        while(TimeCount >= NowAnimation.GetAnimationTime()) //对于一些0秒动画，会连续执行
        {
            TimeCount = 0f;
            if (GetCount() <= 0)
            {
                ExecuteEnd();
                break;
            }
            else
            {
                NowAnimation = PopTop();
                NowAnimation.ExecuteAnimation();
            }
        }
    }

    public virtual void AddBottom(BasicAnimation animation)
    {
        animation.SetBattleManager(gameManager);

        if (NowAnimation == null)
        {
            NowAnimation = animation;
            NowAnimation.ExecuteAnimation();
            if(NowAnimation.GetAnimationTime() <= 0)
            {
                ExecuteEnd(); //如果动画时间为0，直接置空
            }
        }
        else
        {
            animations.Insert(0, animation);
        }
    }
    public BasicAnimation PopTop()
    {
        BasicAnimation temp = animations[animations.Count - 1];
        animations.RemoveAt(animations.Count - 1);
        return temp;
    }
    public int GetCount()
    {
        return animations.Count;
    }

    public bool IsExecuting()
    {
        if(NowAnimation == null)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    public void ExecuteEnd()
    {
        NowAnimation = null;
        ExecuteFinished?.Invoke();
    }
}
