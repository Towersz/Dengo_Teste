using UnityEngine;
using UnityEngine.UI;
using PrimeTween;
public class Carta : MonoBehaviour
{
    [SerializeField] private Image iconImage;

    public Sprite hiddenIcon;
    public Sprite showIcon;

    public CartaManager manager;

    public bool isSelected;
    


    public void OnCartaClick()
    {
        manager.CartaSelect(this);
    }

    public void SetIcon(Sprite sp)
    {
        showIcon = sp;
    }

    public void Show()
    {
        Tween.Rotation(transform,
            new Vector3(0f, 180f, 0f), 0.2f);

        Tween.Delay(0.2f, () => iconImage.sprite = showIcon);
        isSelected = true;
    }

    public void Hide()
    {
        Tween.Rotation(transform,
            new Vector3(0f, 0f, 0f), 0.2f);

        Tween.Delay(0.3f, () =>
        {
            iconImage.sprite = hiddenIcon;
            isSelected = false;
        });
    }
}
