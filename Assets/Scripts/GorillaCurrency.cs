
using UnityEngine;

public class GorillaCurrency : MonoBehaviour
{
    private const string CoinsKey = "GORILLA_COINS";

    public int Coins { get; private set; }

    void Awake()
    {
        Load();
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0)
            return;

        Coins = (int)Mathf.Min(
            (long)Coins + amount,
            int.MaxValue
        );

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

    public void ResetCoins()
    {
        Coins = 0;
        Save();
    }

    public void Load()
    {
        Coins = Mathf.Max(
            0,
            PlayerPrefs.GetInt(CoinsKey, 0)
        );
    }

    void Save()
    {
        PlayerPrefs.SetInt(CoinsKey, Coins);
        PlayerPrefs.Save();
    }
}
