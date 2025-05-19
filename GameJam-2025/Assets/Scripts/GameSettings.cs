// GameSettings.cs
public enum GameMode { Normal, Endless }
public enum Difficulty { Normal, Hard }

public static class GameSettings
{
    public static GameMode Mode = GameMode.Normal;
    public static Difficulty Diff = Difficulty.Normal;
}
