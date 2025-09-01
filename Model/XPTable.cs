using System;
using System.Collections.Generic;

public class XPTable
{
    public List<LevelXPData> Levels { get; private set; } = new List<LevelXPData>();

    public XPTable(string csvContent)
    {
        LoadFromContent(csvContent);
    }

    private void LoadFromContent(string content)
    {
        if (string.IsNullOrEmpty(content))
            throw new ArgumentException("CSV content cannot be empty or null");

        string[] data = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        for (int i = 1; i < data.Length; i++) // skip header
        {
            string[] row = data[i].Split(',');

            var entry = new LevelXPData(
                int.Parse(row[0]),
                int.Parse(row[1])
            );

            Levels.Add(entry);
        }
    }
}
