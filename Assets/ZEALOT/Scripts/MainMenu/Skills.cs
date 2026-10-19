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
    public short requiredSkillID;

    public short[] prices = new short[] {0, 10, 20, 30, 40, 50 };
    public short[] ammount = new short[] {1, 1, 1, 2, 2, 3 };
    public short[] flatValue = new short[] {0, 0, 0, 0, 0, 0 };

}

public class Skills : MonoBehaviour
{
    public SkillsManager manager;

    public SkillInfo SkillData;

    void Start()
    {
        manager = GetComponent<SkillsManager>();
        manager.FixOnStart(this);
    }

    public void Clicked()
    {
        manager.Upgrade(this);
    }
}