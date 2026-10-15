using JetBrains.Annotations;
using System;
using UnityEditor.Rendering.Universal;
using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class SkillInfo 
{
    public short id;
    public string skillName;
    public string skillDesc;

    public short[] Prices = new short[] { 10, 20, 30, 40 };
    public short[] Ammount = new short[] { 1, 1, 2, 2, 3 };
    public short[] multiplier = new short[] { 1, 1, 1, 1, 1 };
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