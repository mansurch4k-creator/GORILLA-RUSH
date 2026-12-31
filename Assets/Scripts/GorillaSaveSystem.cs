
using UnityEngine;

public class GorillaSaveSystem : MonoBehaviour
{
    public GorillaCharacter gorilla;

    private const string ColorKey = "GORILLA_COLOR";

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
            return;

        int index = PlayerPrefs.GetInt(ColorKey, 0);

        GorillaColorSelector selector =
            GetComponent<GorillaColorSelector>();

        if (selector != null)
            selector.SelectColor(index);
    }
}
