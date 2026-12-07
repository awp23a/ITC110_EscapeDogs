using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

[DefaultExecutionOrder(-10)]
public class InventoryManager : MonoBehaviour
{
    [InspectorLabel("Player Script")]

    public PlayerController player;
    public int buffsStored = 0;

    [InspectorLabel("Default Player Values")]
    public int startMaxHP;
    public int startAtk;
    public float startDef;
    public float startCritChance;
    public float startCritMult;
    public float startHealPercent;
    public float startSkipChance;

    [InspectorLabel("Multipliers")]
    public float maxHPMod;
    public float atkMod;
    public float defMod;
    public float critChanceMod;
    public float critDamageMod;
    public float healPercentMod;
    public float skipTurnChance;

    public InventoryItem selectedDog = null;
    public UnityEngine.UI.Image inventoryDisplay;
    public TextMeshProUGUI inventoryDescription;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // initialize all the values
        startMaxHP = player.maxhp;
        startAtk = player.atk;
        startDef = player.def;
        startCritChance = player.critChance;
        startCritMult = player.critMult;
        startHealPercent = player.healPercent;
        startSkipChance = 0f;
    }

    public void UpdatePlayerValues()
    {
        int prevMaxHP = player.maxhp;

        // integer based, treat it as an X% increase (multiply start by 1.X)
        player.maxhp = (int)(startMaxHP * (maxHPMod + 1f));
        player.atk = (int)(startAtk * (atkMod + 1f));
        // float based, treat it as an X% bonus (add X to start)
        player.def = startDef + defMod;
        player.critChance = startCritChance + critChanceMod;
        player.critMult = startCritMult + critDamageMod;
        player.healPercent = startHealPercent + healPercentMod;
        player.skipTurnChance = skipTurnChance; // the player never starts with a chance to skip turn

        // update the player's current health to match the percentage of the new health
        float playerHealthPercent = (float)player.hp / prevMaxHP;
        player.hp = (int)(playerHealthPercent * player.maxhp);

        player.gameManager.hud.UpdateHealth();
    }

    // this script is for when a dog is "clicked"
    public void SelectDog(InventoryItem dog = null)
    {
        if( dog != selectedDog && dog != null )
        {
            selectedDog = dog;
            inventoryDisplay.sprite = selectedDog.gameObject.GetComponent<UnityEngine.UI.Image>().sprite;
            inventoryDisplay.color = Color.white;
            inventoryDescription.SetText(selectedDog.description);
        }
        else
        {
            selectedDog = null;
            inventoryDisplay.sprite = null;
            inventoryDisplay.color = new Color32(255, 255, 255, 64);
            inventoryDescription.SetText("Select a dog to view their stats.");
        }
    }

    // this script is for the release button
    public void ReleaseDog()
    {
        if( selectedDog != null )
        {
            Destroy(selectedDog.gameObject);
            selectedDog = null;
            SelectDog();
        }
    }
}
