using System;
using System.Collections.Generic;
using System.IO;

public class PlayerXPSystem
{
    private int _currentXP;
    private int _currentLevel;
    private XPTable _xpTable;
    private Dictionary<string, int> _taskXPValues;

    public PlayerXPSystem(XPTable xpTable)
    {
        _currentXP = 0;
        _currentLevel = 1;
        _xpTable = xpTable;
        LoadTaskXPValues();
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

    public void RewardXPForTask(string taskCategory)
    {
        if (_taskXPValues.TryGetValue(taskCategory, out int xp))
        {
            GainXP(xp);
        }
        else
        {
            throw new ArgumentException("Invalid task category");
        }
    }

    private void LoadTaskXPValues()
    {
        var path = "Assets/Resources/TaskXPValues.csv";
        var lines = File.ReadAllLines(path);
        _taskXPValues = new Dictionary<string, int>();

        for (int i = 1; i < lines.Length; i++)
        {
            var parts = lines[i].Split(',');
            _taskXPValues[parts[0]] = int.Parse(parts[1]);
        }
    }

    public int CurrentLevel => _currentLevel;
    public int CurrentXP => _currentXP;
    public int XPToNextLevel =>
        _currentLevel < _xpTable.Levels.Count
            ? _xpTable.Levels[_currentLevel - 1].XPToNextLevel
            : 0;
}
