using System;
using UnityEngine;

public static class GameProgress
{
    private const string TotalCoinsKey = "Lepeshka.TotalSeeds";

    public static event Action<int> TotalCoinsChanged;

    public static int TotalCoins => Mathf.Max(0, PlayerPrefs.GetInt(TotalCoinsKey, 0));

    public static void AddCoins(int amount)
    {
        if (amount <= 0)
            return;

        int total = TotalCoins + amount;
        PlayerPrefs.SetInt(TotalCoinsKey, total);
        PlayerPrefs.Save();
        TotalCoinsChanged?.Invoke(total);
    }
}
