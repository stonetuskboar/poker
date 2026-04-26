using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LanguageManager : MonoBehaviour
{
    public ImageTextButton englishButton;
    public ImageTextButton chineseButton;


    public void Awake()
    {
        englishButton.PointerClicked += StartAsEnglish;
        chineseButton.PointerClicked += StartAsChinese;
    }
    public void Start()
    {
        AudioManager.instance.PlayBGM("start");
    }



    public void StartAsChinese()
    {
        GameDataManager.Instance.textData.type = TextData.Type.Chinese;
        SceneManager.LoadScene("GameScene");
    }

    public void StartAsEnglish()
    {
        GameDataManager.Instance.textData.type = TextData.Type.English;
        SceneManager.LoadScene("GameScene");
    }
}
