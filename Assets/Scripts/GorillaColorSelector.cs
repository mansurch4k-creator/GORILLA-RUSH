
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

    public void SelectColor(int index)
    {
        if (gorilla == null)
            return;

        if (index < 0 || index >= colors.Length)
            return;

        gorilla.gorillaColor = colors[index];

        Renderer[] renderers =
            gorilla.GetComponentsInChildren<Renderer>();

        foreach (Renderer renderer in renderers)
        {
            renderer.material.color = colors[index];
        }
    }
}
