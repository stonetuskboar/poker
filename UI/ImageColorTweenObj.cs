using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ImageColorTweenObj : BasicColorTweenObject
{
    private int fillTweenId = 0;
    public Image image = null;
    protected override void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        if (image == null)
        {
            image = GetComponent<Image>();
        }
        graphic = image;
        SetColor(normalColor);
    }
    public Sprite sprite { get { return image.sprite; }
    
        set { image.sprite = value; }
    }

    public void SetSprite(Sprite sp)
    {
        image.sprite = sp;
        image.SetNativeSize();
    }
    public void SetFillAmount(float amount)
    {
        if (image == null)
        {
            Debug.LogError(transform.name + "image没有初始化");
            return;
        }
        else
        {
            fillTweenId++;
            image.fillAmount = amount;
        }
    }
    public virtual void DoFillAmountTween(float targetFillAmount, float time, Action callBack = null, EaseType type = EaseType.EaseOutQuad, bool IsCallbackRequiredOnComplete = true)
    {
        if (image == null)
        {
            Debug.LogError(transform.name + "image没有初始化");
            return;
        }
        else
        {
            if (time <= 0 || gameObject.activeInHierarchy == false)
            {
                SetFillAmount(targetFillAmount);
                callBack?.Invoke();
                return;
            }
            else
            {
                StartCoroutine(FillAmountTween(targetFillAmount, time, callBack, type, IsCallbackRequiredOnComplete));
            }
        }
    }
    IEnumerator FillAmountTween(float targetFillAmount, float time, Action callback, EaseType type, bool IsCallbackRequiredOnComplete)
    {
        fillTweenId++;
        int id = fillTweenId;
        float nowFillAmount = image.fillAmount;

        float nowTime = 0;
        nowTime += GetTimeDelta();
        Func<float, float> EaseFunc = GetEaseFuncByType(type, time);
        while (nowTime < time && id == fillTweenId)
        {
            image.fillAmount = Mathf.LerpUnclamped(nowFillAmount, targetFillAmount, EaseFunc(nowTime / time));
            yield return null;
            nowTime += GetTimeDelta();
        }

        if (id == fillTweenId)
        {
            if (IsToTarget(type) == true)
            {
                image.fillAmount = targetFillAmount;
            }
            else
            {
                image.fillAmount = nowFillAmount;
            }
            callback?.Invoke();
        }
        else
        {
            if (IsCallbackRequiredOnComplete == false)
            {
                callback?.Invoke();
            }
            //被中断
        }
    }
}
