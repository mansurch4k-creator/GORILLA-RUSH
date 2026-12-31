
using UnityEngine;

public class GorillaColorSelector : MonoBehaviour
{
    public GorillaCharacter gorilla;

    public Color[] colors =
    {
        Color.gray,
        Color.red,
        Color.blue,
        Color.green,
        Color.yellow,
        new Color(0.6f, 0.2f, 0.8f),
        new Color(1f, 0.4f, 0.1f)
    };

    void Start()
    {
        if (gorilla == null)
            gorilla = FindObjectOfType<GorillaCharacter>();

        if (gorilla != null)
            ApplyColor(gorilla.gorillaColor);
    }

    public void SelectColor(int index)
    {
        if (gorilla == null)
            gorilla = FindObjectOfType<GorillaCharacter>();

        if (gorilla == null)
            return;

        if (index < 0 || index >= colors.Length)
            return;

        ApplyColor(colors[index]);

        PlayerPrefs.SetInt("GorillaColorIndex", index);
        PlayerPrefs.Save();
    }

    public void ApplySavedColor()
    {
        int index = PlayerPrefs.GetInt("GorillaColorIndex", 0);

        if (index >= 0 && index < colors.Length)
            ApplyColor(colors[index]);
    }

    void ApplyColor(Color color)
    {
        gorilla.gorillaColor = color;

        Renderer[] renderers =
            gorilla.GetComponentsInChildren<Renderer>();

        foreach (Renderer renderer in renderers)
            renderer.material.color = color;
    }
}

