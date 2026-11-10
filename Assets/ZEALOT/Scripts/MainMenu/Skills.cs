using JetBrains.Annotations;
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[System.Serializable]
public class SkillInfo 
{
    public short id;
    public string name;
    public string desc;
    public short maxLevel;
    public short requirementID;
    public short requiredSkillID;


    public short[] prices = new short[] { 10, 20, 30, 40, 50 };
    public short[] value = new short[] { 1, 1, 1, 1, 1 }; 
}

public class Skills : MonoBehaviour
{
    public SkillInfo SkillData;
    public PlayerData playerData => PlayerData.Instance;
    private SkillsManager manager;
    void Start()
    {
        manager = FindObjectOfType<SkillsManager>();
    }

    public GameObject overlayTemplate;
    public Transform canvasParent;
    private static GameObject currentOverlay;

    

    
    public void SpawnOverlay(Transform buttonTransform)
    {
        Debug.Log("Calledscript");
        if (currentOverlay != null) {Destroy(currentOverlay);}
        currentOverlay = Instantiate(overlayTemplate, canvasParent);
        currentOverlay.SetActive(true);
        //currentOverlay.transform.position = new Vector3(760.02f, 0.040268f,0);

        BuyButtonCreate createbuttonScipt = currentOverlay.GetComponentInChildren<BuyButtonCreate>();

        createbuttonScipt.buyButton.onClick.RemoveAllListeners();
        createbuttonScipt.buyButton.onClick.AddListener(BuySkill);

        createbuttonScipt.SkillName.text = SkillData.name;
        createbuttonScipt.SkillDesc.text = SkillData.desc;
        createbuttonScipt.SkillUpgradeData.text = SkillData.value[playerData.skillLevels[SkillData.id]].ToString() + " -> ";
        if (playerData.skillLevels[SkillData.id] < SkillData.prices.Length) 
        { createbuttonScipt.SkillUpgradeData.text += SkillData.value[playerData.skillLevels[SkillData.id]]; }
        else { createbuttonScipt.SkillUpgradeData.text += "MAXED"; }
        createbuttonScipt.SkillLevel.text = playerData.skillLevels[SkillData.id].ToString();
        createbuttonScipt.buyText.text = SkillData.prices[playerData.skillLevels[SkillData.id]].ToString() + " Skill Points";



    }
    public void DeleteOverlay()
    {
        Destroy(currentOverlay);
    }


    public void BuySkill()
    {
        Debug.Log("Got to skill validation");
        if (manager == null) { Debug.Log("No manager"); }
        manager.Upgrade(this);

        BuyButtonCreate createbuttonScipt = currentOverlay.GetComponentInChildren<BuyButtonCreate>();
        createbuttonScipt.SkillName.text = SkillData.name;
        createbuttonScipt.SkillDesc.text = SkillData.desc;
        createbuttonScipt.SkillUpgradeData.text = SkillData.value[playerData.skillLevels[SkillData.id]].ToString() + " -> ";
        if (playerData.skillLevels[SkillData.id] < SkillData.prices.Length)
        { createbuttonScipt.SkillUpgradeData.text += SkillData.value[playerData.skillLevels[SkillData.id]]; }
        else { createbuttonScipt.SkillUpgradeData.text += "MAXED"; }
        createbuttonScipt.SkillLevel.text = playerData.skillLevels[SkillData.id].ToString();
        createbuttonScipt.buyText.text = SkillData.prices[playerData.skillLevels[SkillData.id]].ToString() + " Skill Points";
    }

}