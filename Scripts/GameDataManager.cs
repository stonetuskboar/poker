using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    public static GameDataManager Instance = null;
    public TextData textData;
    public void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        DontDestroyOnLoad(gameObject);

        textData.Init();
    }

    public void SetTextData(TextData data)
    {
        textData = data; 
        textData.Init();
    }
    public static string S_GetText(int id)
    {
        return Instance.textData.FindText(id);
    }

}
