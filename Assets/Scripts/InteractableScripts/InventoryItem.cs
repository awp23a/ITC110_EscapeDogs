using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using NUnit.Framework;

public enum BuffType
{
    hp,
    atk,
    def,
    critChance,
    critMult,
    healPercent,
    skipChance
}

[DefaultExecutionOrder(-5)]
public class InventoryItem : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler, IPointerClickHandler
{
    public InventoryManager im;
    public BuffType buff;
    public float mod;
    public string description;
    public Vector3 initialPos;

    private Image _image;
    public InventorySlot slot = null;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _image = GetComponent<Image>();

        im = transform.parent.parent.GetComponent<InventoryManager>();
        im.buffsStored += 1;

        // On start, randomly pick which buff to give; all have an equal chance except skip (0.4% or 4/1000, meaning everything else has a 16.6% chance)
        float randomChance = Random.Range(0.0f, 1.0f);
        if (randomChance <= 0.166)
            buff = BuffType.hp;
        else if (randomChance - (1 * 0.166) <= 0.166)
            buff = BuffType.atk;
        else if (randomChance - (2 * 0.166) <= 0.166)
            buff = BuffType.def;
        else if (randomChance - (3 * 0.166) <= 0.166)
            buff = BuffType.critChance;
        else if (randomChance - (4 * 0.166) <= 0.166)
            buff = BuffType.critMult;
        else if (randomChance - (5 * 0.166) <= 0.166)
            buff = BuffType.healPercent;
        else
            buff = BuffType.skipChance;

        string buffType = "";

        // Now, figure out the modifier based on the buff type
        switch(buff)
        {
            case BuffType.hp:
                randomChance = Random.Range(0.05f, 0.10f);
                mod = Mathf.Round(randomChance * 1000f) / 1000f;   // rounds to three decimals (0.XXX)
                buffType = "bonus to your maximum health";
                im.maxHPMod += mod;
                break;
            case BuffType.atk:
                randomChance = Random.Range(0.05f, 0.10f);
                mod = Mathf.Round(randomChance * 1000f) / 1000f;   // rounds to three decimals (0.XXX)
                buffType = "bonus to your attack damage";
                im.atkMod += mod;
                break;
            case BuffType.def:
                randomChance = Random.Range(0.01f, 0.03f);
                mod = Mathf.Round(randomChance * 1000f) / 1000f;   // rounds to three decimals (0.XXX)
                buffType = "mitigation to incoming damage";
                im.defMod += mod;
                break;
            case BuffType.critChance:
                randomChance = Random.Range(0.01f, 0.05f);
                mod = Mathf.Round(randomChance * 1000f) / 1000f;   // rounds to three decimals (0.XXX)
                buffType = "bonus to your chance to land a critical hit";
                im.critChanceMod += mod;
                break;
            case BuffType.critMult:
                randomChance = Random.Range(0.05f, 0.20f);
                mod = Mathf.Round(randomChance * 1000f) / 1000f;   // rounds to three decimals (0.XXX)
                buffType = "bonus to the damage multiplier of a critical hit";
                im.critDamageMod += mod;
                break;
            case BuffType.healPercent:
                randomChance = Random.Range(0.01f, 0.045f);
                mod = Mathf.Round(randomChance * 1000f) / 1000f;   // rounds to three decimals (0.XXX)
                buffType = "bonus to the healing you receive from your bandage";
                im.healPercentMod += mod;
                break;
            case BuffType.skipChance:
                randomChance = Random.Range(0.005f, 0.02f);
                mod = Mathf.Round(randomChance * 1000f) / 1000f;   // rounds to three decimals (0.XXX)
                buffType = "chance to skip the enemies' turns";
                im.skipTurnChance += mod;
                break;
        }

        im.UpdatePlayerValues();

        description = $"Provides a {mod * 100f}% {buffType}";
    }

    public void setSpriteImage(Sprite image)
    {
        GetComponent<Image>().sprite = image;
    }

    private void OnDestroy()
    {
        if (im != null && im.player != null)
        {
            switch (buff)
            {
                case BuffType.hp:
                    im.maxHPMod -= mod;
                    break;
                case BuffType.atk:
                    im.atkMod -= mod;
                    break;
                case BuffType.def:
                    im.defMod -= mod;
                    break;
                case BuffType.critChance:
                    im.critChanceMod -= mod;
                    break;
                case BuffType.critMult:
                    im.critDamageMod -= mod;
                    break;
                case BuffType.healPercent:
                    im.healPercentMod -= mod;
                    break;
                case BuffType.skipChance:
                    im.skipTurnChance -= mod;
                    break;
            }

            im.buffsStored -= 1;
            im.UpdatePlayerValues();
        }
    }

    // Positioning Handler
    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        transform.parent.GetComponent<CanvasGroup>().blocksRaycasts = false;
        initialPos = transform.position;
        Color temp = _image.color;
        temp.a = 0.5f;
        _image.color = temp;
        _image.raycastTarget = false;

        if (slot != null)
        {
            slot.item = null;
            slot.savedItem = null;
        }
        slot = null;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        transform.parent.GetComponent<CanvasGroup>().blocksRaycasts = true;
        Color temp = _image.color;
        temp.a = 1f;
        _image.color = temp;
        _image.raycastTarget = true;

        if (slot == null)
            transform.position = initialPos;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        im.SelectDog(this);
    }
}
