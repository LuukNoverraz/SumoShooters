using UnityEngine;

// What was chosen in the menu, and what is saved between matches
public static class Match
{
    public static bool computer = false;    // Player 2 is played by the computer
    public static int stage = -1;           // -1 is a random stage

    public static int Sumocoins
    {
        get { return PlayerPrefs.GetInt("Sumocoins", 0); }
        set { PlayerPrefs.SetInt("Sumocoins", value); PlayerPrefs.Save(); }
    }

    // 1 is push, -1 is drag
    public static float ShootStyle
    {
        get { return PlayerPrefs.GetFloat("ShootStyle", 1.0f); }
        set { PlayerPrefs.SetFloat("ShootStyle", value); PlayerPrefs.Save(); }
    }

    public static Color GetColor(int player)
    {
        string end = player == 2 ? "2" : "";
        if (PlayerPrefs.HasKey("ChosenColorR" + end))
        {
            return new Color(PlayerPrefs.GetFloat("ChosenColorR" + end), PlayerPrefs.GetFloat("ChosenColorG" + end), PlayerPrefs.GetFloat("ChosenColorB" + end));
        }
        return player == 2 ? new Color(0.0f, 0.172549f, 0.4901961f) : new Color(0.9803922f, 0.08627451f, 0.08627451f);
    }

    public static void SetColor(int player, Color color)
    {
        string end = player == 2 ? "2" : "";
        PlayerPrefs.SetFloat("ChosenColorR" + end, color.r);
        PlayerPrefs.SetFloat("ChosenColorG" + end, color.g);
        PlayerPrefs.SetFloat("ChosenColorB" + end, color.b);
        PlayerPrefs.Save();
    }

    #if UNITY_ANDROID
    // Phones run at 30 frames per second unless you ask for more
    [RuntimeInitializeOnLoadMethod]
    static void SetFrameRate()
    {
        Application.targetFrameRate = 60;
    }
    #endif

    #if UNITY_STANDALONE
    // A tall window, like a phone
    [RuntimeInitializeOnLoadMethod]
    static void SetWindow()
    {
        int height = Mathf.Min(960, Screen.currentResolution.height * 85 / 100);
        Screen.SetResolution(height * 564 / 960, height, false);
    }
    #endif
}
