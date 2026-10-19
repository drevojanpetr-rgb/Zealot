using JetBrains.Annotations;
using System;
using UnityEditor.Rendering.Universal;
using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class SkillInfo 
{
    public short id;
    public string name;
    public string desc;
    public short level;
    public short requiredSkillID;


    public short[] prices = new short[] { 10, 20, 30, 40, 50 };
    public short[] ammount = new short[] { 0, 1, 1, 2, 2, 3 };
    public short[] value = new short[] {0, 1, 1, 1, 1, 1 }; //6 in these too cuz for before they upgrade it --c
}

public class Skills : MonoBehaviour
{
    public SkillsManager manager;

    public SkillInfo SkillData;

    void Start()
    {
        manager = GetComponent<SkillsManager>();
    }

    public void Clicked()
    {
        manager.Upgrade(this);
    }
}