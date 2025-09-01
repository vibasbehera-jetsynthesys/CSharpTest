[System.Serializable]
public class LevelXPData
{
    public int Level { get; private set; }
    public int XPToNextLevel { get; private set; }

    public LevelXPData(int level, int xpToNext)
    {
        Level = level;
        XPToNextLevel = xpToNext;
    }
}
