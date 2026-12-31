
using UnityEngine;

public class GorillaCurrency : MonoBehaviour
{
    private const string CoinsKey = "GORILLA_COINS";

    public int Coins { get; private set; }

    void Awake()
    {
        Coins = PlayerPrefs.GetInt(CoinsKey, 0);
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0) return;

        Coins += amount;
        Save();
    }

    public bool SpendCoins(int amount)
    {
        if (amount <= 0 || Coins < amount)
            return false;

        Coins -= amount;
        Save();
        return true;
    }

    void Save()
    {
        PlayerPrefs.SetInt(CoinsKey, Coins);
        PlayerPrefs.Save();
    }
}
