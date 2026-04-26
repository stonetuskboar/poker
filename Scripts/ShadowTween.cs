using LeTai.TrueShadow;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ShadowTween : MonoBehaviour
{
    public TrueShadow trueShadow;
    private int SizeTweenId = 0;
    private int SpreadTweenId = 0;
    private int DistanceTweenId = 0;
    private int ColorTweenId = 0;
    private bool IsTimeScaled = true;
    protected Func<float> GetTimeDelta = GetScaledTimeDelta;
    protected VibrationCustomData vibrationData = new();

    public void StopAllTween()
    {
        SizeTweenId++;
        SpreadTweenId++;
        DistanceTweenId++;
        ColorTweenId++;
    }

    public void DisableShadow()
    {
        trueShadow.enabled = false;
    }
    public void EnableShadow()
    {
        trueShadow.enabled = true;  
    }

    public Vector3 GetShadowValue(TrueShadow shadow)
    {
        return new Vector3(shadow.Size, shadow.Spread, shadow.OffsetDistance);
    }

    public void SetSize(float size)
    {
        SizeTweenId++;
        trueShadow.Size = size;
    }
    public void SetSpread(float spread)
    {
        SpreadTweenId++;
        trueShadow.Spread = spread;
    }
    public void SetDistance(float distance)
    {
        DistanceTweenId++;
        trueShadow.OffsetDistance = distance;
    }
    public void DoShadowSizeTween(float targetSizeValue, float time, Action callBack = null, EaseType type = EaseType.EaseOutQuad, bool IsCallbackRequiredOnComplete = true)
    {
        if (trueShadow == null)
        {
            Debug.LogError("trueShadow没有初始化");
        }
        else
        {
            if (time <= 0 || gameObject.activeInHierarchy == false || trueShadow.enabled == false)
            {
                SetSize(targetSizeValue);
            }
            else
            {
                StartCoroutine(ShadowSizeTween(targetSizeValue, time, callBack, type, IsCallbackRequiredOnComplete));
            }
        }
    }
    IEnumerator ShadowSizeTween(float targetSizeValue, float time, Action callback, EaseType type, bool IsCallbackRequiredOnComplete)
    {
        SizeTweenId++;
        int id = SizeTweenId;
        float startValue = trueShadow.Size;

        float nowTime = 0;
        nowTime += GetTimeDelta();

        Func<float, float> EaseFunc = GetEaseFuncByType(type, time);
        while (nowTime < time && id == SizeTweenId)
        {
            trueShadow.Size = Mathf.LerpUnclamped(startValue, targetSizeValue, EaseFunc(nowTime / time));
            yield return null;
            nowTime += GetTimeDelta();
        }

        if (id == SizeTweenId)
        {
            if (IsToTarget(type) == true)
            {
                trueShadow.Size = targetSizeValue;
            }
            else
            {
                trueShadow.Size = startValue;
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
    public void DoShadowSpreadTween(float targetSpreadValue, float time, Action callBack = null, EaseType type = EaseType.EaseOutQuad, bool IsCallbackRequiredOnComplete = true)
    {
        if (trueShadow == null)
        {
            Debug.LogError("trueShadow没有初始化");
        }
        else
        {
            if (time <= 0 || gameObject.activeInHierarchy == false || trueShadow.enabled == false)
            {
                SetSpread(targetSpreadValue);
            }
            else
            {
                StartCoroutine(ShadowSpreadTween(targetSpreadValue, time, callBack, type, IsCallbackRequiredOnComplete));
            }
        }
    }
    IEnumerator ShadowSpreadTween(float targetSpreadValue, float time, Action callback, EaseType type, bool IsCallbackRequiredOnComplete)
    {
        SpreadTweenId++;
        int id = SpreadTweenId;
        float startValue = trueShadow.Spread;

        float nowTime = 0;
        nowTime += GetTimeDelta();

        Func<float, float> EaseFunc = GetEaseFuncByType(type, time);
        while (nowTime < time && id == SpreadTweenId)
        {
            trueShadow.Spread = Mathf.LerpUnclamped(startValue, targetSpreadValue, EaseFunc(nowTime / time));
            yield return null;
            nowTime += GetTimeDelta();
        }

        if (id == SpreadTweenId)
        {
            if (IsToTarget(type) == true)
            {
                trueShadow.Spread = targetSpreadValue;
            }
            else
            {
                trueShadow.Spread = startValue;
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

    public void DoShadowDistanceTween(float targetDistanceValue, float time, Action callBack = null, EaseType type = EaseType.EaseOutQuad, bool IsCallbackRequiredOnComplete = true)
    {
        if (trueShadow == null)
        {
            Debug.LogError("trueShadow没有初始化");
        }
        else
        {
            if (time <= 0 || gameObject.activeInHierarchy == false || trueShadow.enabled == false)
            {
                SetDistance(targetDistanceValue);
            }
            else
            {
                StartCoroutine(ShadowDistanceTween(targetDistanceValue, time, callBack, type, IsCallbackRequiredOnComplete));
            }
        }
    }
    IEnumerator ShadowDistanceTween(float targetDistanceValue, float time, Action callback, EaseType type, bool IsCallbackRequiredOnComplete)
    {
        DistanceTweenId++;
        int id = DistanceTweenId;
        float startValue = trueShadow.OffsetDistance;

        float nowTime = 0;
        nowTime += GetTimeDelta();

        Func<float, float> EaseFunc = GetEaseFuncByType(type, time);
        while (nowTime < time && id == DistanceTweenId)
        {
            trueShadow.OffsetDistance = Mathf.LerpUnclamped(startValue, targetDistanceValue, EaseFunc(nowTime / time));
            yield return null;
            nowTime += GetTimeDelta();
        }

        if (id == DistanceTweenId)
        {
            if (IsToTarget(type) == true)
            {
                trueShadow.OffsetDistance = targetDistanceValue;
            }
            else
            {
                trueShadow.OffsetDistance = startValue;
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
    IEnumerator Delay(float time, Action callback)
    {
        if (IsTimeScaled == true)
        {
            yield return new WaitForSeconds(time);
        }
        else
        {
            yield return new WaitForSecondsRealtime(time);
        }

        callback?.Invoke();
    }

    public Func<float, float> GetEaseFuncByType(EaseType type, float time)
    {
        if (type == EaseType.VibrationCustom)
        {
            return VibrationCustom;
        }
        else
        {
            return EasingFunc.GetEaseFuncByType(type, time);
        }
    }
    public bool IsToTarget(EaseType type)
    {
        if (type == EaseType.PunchDefault || type == EaseType.ShakeDefault)
        {
            return false;
        }
        else if (type == EaseType.VibrationCustom)
        {
            if (vibrationData.IsToTarget == false)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        else
        {
            return true;
        }
    }

    public float VibrationCustom(float X)
    {
        return vibrationData.VibrationCustom(X);
    }
    public float VibrationCustom(float X, float SeedPlus)
    {
        return vibrationData.VibrationCustom(X, SeedPlus);
    }

    public VibrationCustomData GetVibrationData()
    {
        return vibrationData;
    }
    public void SetTimeScaled(bool IsScaled)
    {
        IsTimeScaled = IsScaled;
        if (IsScaled == false)
        {
            GetTimeDelta = GetUnScaledTimeDelta;
        }
        else
        {
            GetTimeDelta = GetScaledTimeDelta;
        }
    }



    public static float GetScaledTimeDelta()
    {
        return Time.deltaTime;
    }
    public static float GetUnScaledTimeDelta()
    {
        return Time.unscaledDeltaTime;
    }



}
