using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorWin : MonoBehaviour
{
    public GameManager gameManager => GameObject.Find("Canvas").GetComponent<GameManager>();
    public GameObject self => gameObject;
    public Vector2Int gridPos => Vector2Int.FloorToInt(new Vector2(transform.position.x, transform.position.y));
    bool activating = false;

    private void Awake()
    {
        // immediately unparent
        transform.parent = null;
    }

    private void Start()
    {
        // Debug.Log($"GameManager Found: {gameManager != null}; GameManager Registry Found: {gameManager.registry != null}");
        gameManager.registry.RegisterPOI(gameObject);
        gameManager.gridManager.grid[new Vector3Int(gridPos.x, gridPos.y, 0)].thingOnTile = Things.Interactable;
    }

    public void Interact()
    {
        if (activating)
        {
            return;
        }

        activating = true;

        bool bossInList = false;
        foreach( IEnemyTurn enemy in gameManager.registry.enemies )
        {
            bossInList = bossInList || enemy.go.GetComponent<EnemyController>().logic == EnemyLogic.boss;
        }

        if( !bossInList )
        {
            // move to the HUB scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);


            // clear the door
            Destroy(gameObject);
        }
        else
        {
            activating = false;
        }
    }

    void OnDestroy()
    {
        if (gameManager != null && gameManager.gridManager != null && gameManager.registry != null && gameManager.gridManager.grid != null && self != null)
        {
            gameManager.gridManager.grid[Vector3Int.FloorToInt(self.transform.position)].thingOnTile = Things.Nothing;
            gameManager.registry.UnregisterPOI(self);
        }
    }
}
