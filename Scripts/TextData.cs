using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "TextData", menuName = "Data/TextData")]
public class TextData : ScriptableObject
{
    public Type type;
    public List<TextElement> TextList;
    public Dictionary<int, TextElement> TextDic;

    public enum Type
    {
        English,
        Chinese,
    }

    public void Init()
    {
        TextDic = new();
        for (int i = 0; i < TextList.Count; i++)
        {
            if (TextDic.ContainsKey(TextList[i].id) == false)
            {
                TextDic.Add(TextList[i].id, TextList[i]);
            }
        }
    }

    public string FindText(int id)
    {
        if(TextDic.ContainsKey(id))
        {
            if (type == Type.English)
            {
                return TextDic[id].text_Eng;
            }
            else
            {
                return TextDic[id].text;
            }
        }
        else
        {
            return "没找到这个id" + id;
        }
    }
}


[Serializable]
public class TextElement
{
    public int id;
    //功能注释
    public string 功能注释;
    public string text;
    [TextArea]
    public string text_Eng;
}