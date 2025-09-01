using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string filePath = "Assets/Resources/XP_Balancing_50_Levels.csv";
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Error: File not found at {filePath}");
                return;
            }

            string csvContent = File.ReadAllText(filePath);
            XPTable xpTable = new XPTable(csvContent);
            PlayerXPSystem playerXPSystem = new PlayerXPSystem(xpTable);
            playerXPSystem.GainXP(5500); // Gain 150 XP at a time
            Console.WriteLine($"Current Level: {playerXPSystem.CurrentLevel}, Current XP: {playerXPSystem.CurrentXP}, XP to Next Level: {playerXPSystem.XPToNextLevel}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
