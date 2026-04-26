
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossIcon : MonoBehaviour
{
    public TextMeshProUGUI value;
    public BasicUIView IconView;
    public Image Icon;
    private Vector3 ogPosition;
    public Sprite DefenseIcon;
    public Sprite AttackIcon;
    // Start is called before the first frame update
    void Start()
    {
        ogPosition = transform.localPosition;
        StartHover();
    }

    public void SetDefense(float value)
    {
        this.value.text = ((int)value).ToString();
        Icon.sprite = DefenseIcon;
    }
    public void SetAttack(float value)
    {
        this.value.text = ((int)value).ToString();
        Icon.sprite = AttackIcon;
    }
    public void StartHover()
    {
        IconView.DoLocalPositionTween(ogPosition + new Vector3(0, 20, 0), 1f, type: EaseType.EaseInOutBack,callBack: StartUnHover);
        IconView.DoLocalScaleTween(new Vector3(0.98f, 1.02f, 1f), 1f, type: EaseType.EaseInOutBack);
    }

    public void StartUnHover()
    {
        IconView.DoLocalPositionTween(ogPosition, 1f,type:EaseType.EaseInOutBack, callBack: StartHover);
        IconView.DoLocalScaleTween(new Vector3(1.02f, 0.98f, 1f), 1f, type: EaseType.EaseInOutBack);
    }


    public void SetPosition(Vector3 p)
    {
        IconView.StopEveryTween();
        transform.localPosition = p;
        ogPosition = p;
        StartHover();
    }
}
