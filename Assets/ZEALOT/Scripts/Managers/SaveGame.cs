using System;
using System.IO;
using UnityEngine;
using Unity.VisualScripting;
using UnityEngine.Rendering;
using UnityEngine.InputSystem;
using static PlayerStats;


public class SaveSystem : MonoBehaviour
{
    private PlayerStats playerStats;
    public void Update()
    {
        if (PlayerData.Instance != null && Input.GetKeyDown(PlayerData.Instance.keybinds.saveButton))
        {
            SaveGame();
        }
        else if (PlayerData.Instance != null && Input.GetKeyDown(PlayerData.Instance.keybinds.loadButton))
        {
            LoadGame();
        }
    }

    private void SaveGame()
    {
        PlayerStats.SaveObject saveObject = PlayerStats.Instance.Save();
        string json = JsonUtility.ToJson(saveObject);
        File.WriteAllText(Application.dataPath + "/ZEALOT/Saves/savefile.sav", json);
    }
    private void LoadGame()
    {
        string json = File.ReadAllText(Application.dataPath + "/ZEALOT/Saves/savefile.sav");
        PlayerStats.SaveObject saveObject = JsonUtility.FromJson< PlayerStats.SaveObject> (json);
        PlayerStats.Instance.Load(saveObject);
    }
}
