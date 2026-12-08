using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("---- Audio Source ----")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource SFXSource;
    [SerializeField] private AudioSource bossMusicSource;

    private GameManager gameManager;

    private void Start()
    {
        gameManager = GameObject.Find("Canvas").GetComponent<GameManager>();
        UpdateBossMusic();
    }

    public void UpdateBossMusic()
    {
        bool bossInList = false;

        foreach (IEnemyTurn enemy in gameManager.registry.enemies)
        {
            if (enemy.go.GetComponent<EnemyController>().logic == EnemyLogic.boss)
            {
                bossInList = true;
                break;
            }
        }

        musicSource.mute = bossInList;

        if (bossInList && !bossMusicSource.isPlaying)
        {
            bossMusicSource.Play();
        }
        else if (!bossInList)
        {
            bossMusicSource.Stop();
        }
    }
}