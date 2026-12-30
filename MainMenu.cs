using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    void OnGUI()
    {
        GUI.Box(new Rect(20, 20, 300, 300), "GORILLA RUSH");

        if (GUI.Button(new Rect(50, 80, 240, 50), "PLAY"))
        {
            SceneManager.LoadScene("Forest");
        }

        if (GUI.Button(new Rect(50, 145, 240, 50), "COSMETICS"))
        {
            Debug.Log("Cosmetics opened");
        }

        if (GUI.Button(new Rect(50, 210, 240, 50), "SETTINGS"))
        {
            Debug.Log("Settings opened");
        }
    }
}
