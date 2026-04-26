using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PhaseController : MonoBehaviour
{
    public List<Sprite> bossSprites;
    public List<Sprite> BackGroundSprites;
    public List<Sprite> FrontGroundSprites;
    public List<Vector3> IconPositions;
    public List<int> BossHealth;
    public TextMeshProUGUI NameText;
    public List<int> BossNameStr;
    public Image BossImage;
    public Sprite BossDeadSprite;
    public Image BackGroundImage;
    public Image FrontGroundImage;
    public Boss boss;
    public void ChangeToPhase(int value)
    {
        if(value < 3 && value >= 0)
        {
            BossImage.sprite = bossSprites[value];
            BackGroundImage.sprite = BackGroundSprites[value];
            FrontGroundImage.sprite = FrontGroundSprites[value];

            boss.BossIcon.SetPosition( IconPositions[value]);
            boss.health = BossHealth[value];
            boss.MaxHealth = BossHealth[value];
            boss.UpdateLife();
            NameText.text = GameDataManager.S_GetText(BossNameStr[value]);
            boss.NowPhase = value;
        }
        if (value == 1)
        {
            AudioManager.instance.PlayBGM("thriller");
        }
        else if (value == 2)
        {
            AudioManager.instance.PlayBGM("battle");
        }
    }
}
