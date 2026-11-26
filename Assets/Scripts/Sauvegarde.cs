using UnityEngine;

public static class Sauvegarde
{
    public static int Defaites()
    {
        return PlayerPrefs.GetInt("defaites", 0);
    }

    public static void AjouterDefaite()
    {
        PlayerPrefs.SetInt("defaites", Defaites() + 1);
    }

    public static float Bonus()
    {
        return Defaites() * 30f;
    }

    public static bool Miroir()
    {
        return Defaites() >= 2;
    }
}
