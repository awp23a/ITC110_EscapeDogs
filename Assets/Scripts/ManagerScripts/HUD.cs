using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    public Image bandageUnused;
    public Image bandageUsed;
    public Slider playerHealth;
    public TextMeshProUGUI playerHealthNumber;
    public GameManager gm;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gm = GetComponent<GameManager>();
        playerHealth.minValue = 0;
        playerHealth.maxValue = gm.player.maxhp;
        playerHealth.value = playerHealth.maxValue;

        playerHealthNumber.SetText($"{gm.player.maxhp} / {gm.player.maxhp}");
    }

    public void UpdateHealth()
    {
        playerHealth.value = gm.player.hp; 
        playerHealthNumber.SetText($"{gm.player.hp} / {gm.player.maxhp}");
    }
}
