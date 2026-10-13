using UnityEngine;
using System.IO;

public static class SaveSystem
{
    // Application.persistentDataPath automatically finds the correct save folder on Windows, Mac, iOS, or Android
    private static string savePath = Application.persistentDataPath + "/player.json";

    public static void SavePlayer(PlayerStats player)
    {
        SaveData data = new SaveData(player);
        string json = JsonUtility.ToJson(data, true); // true makes the JSON readable

        File.WriteAllText(savePath, json);
        Debug.Log("Game Saved to: " + savePath);
    }

    public static SaveData LoadPlayer()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            return data;
        }
        else
        {
            Debug.LogWarning("Save file not found at " + savePath);
            return null;
        }
    }
}