
using UnityEngine;

public class GorillaSaveSystem : MonoBehaviour
{
    public GorillaCharacter gorilla;

    private const string ColorKey = "GorillaColorIndex";

    void Start()
    {
        LoadColor();
    }

    public void SaveColor(int index)
    {
        PlayerPrefs.SetInt(ColorKey, index);
        PlayerPrefs.Save();
    }

    public void LoadColor()
    {
        if (gorilla == null)
            gorilla = FindObjectOfType<GorillaCharacter>();

        GorillaColorSelector selector =
            FindObjectOfType<GorillaColorSelector>();

        if (gorilla == null || selector == null)
            return;

        int index = PlayerPrefs.GetInt(ColorKey, 0);

        selector.SelectColor(index);
    }
}
