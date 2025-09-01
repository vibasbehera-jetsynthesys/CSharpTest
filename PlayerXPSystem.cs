public class PlayerXPSystem
{
    private int _currentXP;
    private int _currentLevel;
    private XPTable _xpTable;

    public PlayerXPSystem(XPTable xpTable)
    {
        _currentXP = 0;
        _currentLevel = 1;
        _xpTable = xpTable;
    }

    public void GainXP(int xp)
    {
        _currentXP += xp;

        while (_currentXP >= _xpTable.Levels[_currentLevel - 1].XPToNextLevel)
        {
            _currentXP -= _xpTable.Levels[_currentLevel - 1].XPToNextLevel;
            _currentLevel++;
            // Check if _currentLevel exceeds the max level
            if (_currentLevel > _xpTable.Levels.Count)
            {
                _currentLevel = _xpTable.Levels.Count;
                _currentXP = 0; // No more XP can be gained
            }
        }
    }

    public int CurrentLevel => _currentLevel;
    public int CurrentXP => _currentXP;
    public int XPToNextLevel => _currentLevel < _xpTable.Levels.Count ? _xpTable.Levels[_currentLevel - 1].XPToNextLevel : 0;
}
