using UnityEngine;
using UnityEngine.UI;

// One color button on the customization screen
public class StoreController : MonoBehaviour
{
    public int player = 1;
    public Color color;
    public Image image;
    public Sprite empty;
    public Sprite checkmark;
    public MenuController menu;

    public void Choose()
    {
        Match.SetColor(player, color);
        menu.ShowColors();
    }

    public void ShowChosen()
    {
        Color chosen = Match.GetColor(player);
        float difference = Mathf.Abs(chosen.r - color.r) + Mathf.Abs(chosen.g - color.g) + Mathf.Abs(chosen.b - color.b);
        image.sprite = difference < 0.02f ? checkmark : empty;
    }
}
