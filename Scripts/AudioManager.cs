using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource SfxSource;
    public List<AudioSourceController> bgmList;
    public AudioSourceController mainBgm;
    public List<Audios> audioList = new();
    public List<BgmData> bgmDataList = new();
    public static AudioManager instance = null;

    public void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
        mainBgm = bgmList[0];
    }
    public AudioSourceController NonMainBgm()
    {
        for (int i = 0; i < bgmList.Count; i++)
        {
            if (bgmList[i] != mainBgm)
            {
                return bgmList[i];
            }
        }
        return mainBgm;
    }
    public AudioSourceController SwitchMainBgm()
    {
        for(int i = 0; i < bgmList.Count; i++)
        {
            if (bgmList[i] != mainBgm)
            {
                mainBgm = bgmList[i];
                break;
            }
        }
        return mainBgm;
    }

    public void PlayBGM(string name)
    {
        BgmData data = FindBgmData(name);
        mainBgm.PlayMusic(data);
    }

    public void SetSfxVolume(float value)
    {
        SfxSource.volume = value;
    }

    public BgmData FindBgmData(string name)
    {
        for (int i = 0; i < bgmDataList.Count; i++)
        {
            if (bgmDataList[i].name == name)
            {
                return bgmDataList[i];
            }
        }
        Debug.Log("Ã»ÕÒµ½ÒôÀÖ"+ name);
        return bgmDataList[0];
    }

    public void playSfxSound(string name)
    {
        for (int i = 0; i < audioList.Count; i++)
        {
            if(audioList[i].name == name)
            {
                SfxSource.PlayOneShot(audioList[i].clip);
                return;
            }
        }
    }
   
}

[Serializable]
public class Audios
{
    public string name;
    public AudioClip clip;
}

[Serializable]
public class BgmData
{
    public string name;
    public AudioClip clip;
    public double loopStartTime;
    public double loopEndTime;
}