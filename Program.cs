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

            // Reward player with XP for each task
            playerXPSystem.RewardXPForTask("Easy");
            playerXPSystem.RewardXPForTask("Easy");
            playerXPSystem.RewardXPForTask("Easy");
            playerXPSystem.RewardXPForTask("Easy");
            playerXPSystem.RewardXPForTask("Moderate");
            playerXPSystem.RewardXPForTask("Moderate");
            playerXPSystem.RewardXPForTask("Moderate");
            playerXPSystem.RewardXPForTask("Hard");
            playerXPSystem.RewardXPForTask("Hard");

            Console.WriteLine(
                $"Current Level: {playerXPSystem.CurrentLevel},"
                    + $"Current XP: {playerXPSystem.CurrentXP},"
                    + $"XP to Next Level: {playerXPSystem.XPToNextLevel}"
            );
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
