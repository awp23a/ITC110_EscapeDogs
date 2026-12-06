using Unity.VisualScripting;
using UnityEngine;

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
        float playerHealthPercent = player.hp / prevMaxHP;
        player.hp = (int)(playerHealthPercent * player.maxhp);

        player.gameManager.hud.UpdateHealth();
    }
}
