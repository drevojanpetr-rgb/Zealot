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
        if (Keyboard.current.oKey.wasPressedThisFrame)
        {
            SaveGame();
        }
        else if(Keyboard.current.lKey.wasPressedThisFrame)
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
