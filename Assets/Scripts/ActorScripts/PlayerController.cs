using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DefaultExecutionOrder(0)]
public class PlayerController : MonoBehaviour
{
    // SCRIPT REFERENCE
    public GameManager gameManager;  // GameManager - the script that links to everything else
    public CreatureAnimationManager animManager;    // AnimationManager - send commands to the animation manager to control sprite animation
    public InventoryManager inventory;
    public PauseMenu pause;
    public OptionsMenu options;

    // INPUT SCHEMES
    public InputActionReference playerMove;
    public InputActionReference playerWait;
    public InputActionReference playerHeal;
    public InputActionReference playerInventory;
    public InputActionReference pauseMenu;

    // OTHER VARIABLES
    public bool isInInventory = false;
    public bool isPaused = false;
    public float moveSpeed = 5f;    // adjust this to change how fast the sprite moves to its logic point
    public Transform logicPoint;

    // ATTACK / DEFENSE DATA
    // INT values are actual values
    // FLOAT values are percentages or multipliers
    public int maxhp = 1000;
    public int hp = 1000;
    public float def = 0f;
    public int atk = 50;
    public float critChance = 0.01f;
    public float critMult = 1.5f;
    public float healPercent = 0.10f;
    public float skipTurnChance = 0f;
    public bool canHeal = true;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logicPoint.parent = null;   // unassign the parent so movement is not infinite
        // Debug.Log($"Test: {Vector3Int.FloorToInt(new Vector3(-1.5f, -1.5f, 0f))}");
    }

    // Update is called once per frame
    void Update()
    {
        if (hp <= 0)
        {
            animManager.Defeat();
        }
        if( hp <= 0 && gameManager.IsPlayerTurn())
        {
            // trigger all objects in the items of the inventory
            foreach( Transform child in inventory.gameObject.transform )
            {
                if( child.GetComponent<InventorySlot>() != null )
                {
                    child.GetComponent<InventorySlot>().OnLose();
                }
            }

            // load the previous scene (the HUB)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
        }

        // see if we're trying to open the pause menu
        if( pauseMenu.action.WasPressedThisFrame() && !isInInventory )
        {
            isPaused = !isPaused;
            if( isPaused )
            {
                pause.gameObject.GetComponent<Canvas>().enabled = true;
                pause.gameObject.GetComponent<GraphicRaycaster>().enabled = true;
            }
            else
            {
                pause.Resume();
            }
        }

        // see if we're trying to call the inventory; if so, toggle it
        if ( playerInventory != null && !isPaused )
        {
            if (playerInventory.action.WasPressedThisFrame() || (pauseMenu.action.WasPressedThisFrame() && isInInventory))
            {
                if (isInInventory)
                {
                    isInInventory = false;
                    inventory.gameObject.GetComponent<Canvas>().enabled = false;
                    inventory.gameObject.GetComponent<GraphicRaycaster>().enabled = false;
                }
                else
                {
                    isInInventory = true;
                    inventory.gameObject.GetComponent<Canvas>().enabled = true;
                    inventory.gameObject.GetComponent<GraphicRaycaster>().enabled = true;
                }
            }
        }

        // repeated condition we've checked: is the player sprite close to the player's position
        bool inPosition = Vector3.Distance(transform.position, logicPoint.position) <= 0.05f;
        if (inPosition)
        {
            animManager.WalkingN = false;
            animManager.WalkingE = false;
            animManager.WalkingS = false;
            animManager.WalkingW = false;
        }

        // check for wait or heal first
        if( gameManager.IsPlayerTurn() && playerWait.action.WasPressedThisFrame() && inPosition && !isInInventory && !isPaused )
        {
            // player's turn and they want to wait
            // Debug.Log("Player chose to wait; starting enemy turn");
            gameManager.StartEnemyTurn();
        }
        else if( gameManager.IsPlayerTurn() && playerHeal.action.WasPressedThisFrame() && inPosition && canHeal && !isInInventory && !isPaused )
        {
            canHeal = false;
            hp = (hp + (int)(healPercent * maxhp)) > maxhp ? maxhp : hp + (int)(healPercent * maxhp);
            animManager.Healing();
            gameManager.StartEnemyTurn();
            gameManager.hud.playerHealth.value = hp;
            gameManager.hud.playerHealthNumber.SetText($"{hp} / {maxhp}");
            gameManager.hud.bandageUnused.gameObject.SetActive(false);
            gameManager.hud.bandageUsed.gameObject.SetActive(true);
        }

        // if we didn't wait, then check to see if we moved
        Vector2Int moveDirection = Vector2Int.FloorToInt(playerMove.action.ReadValue<Vector2>());
        if( gameManager.IsPlayerTurn() && moveDirection != Vector2Int.zero && inPosition && !isInInventory && !isPaused )
        {
            gameManager.WaitForAction();
            Move(moveDirection);
        }
        //else if(moveDirection != Vector2Int.zero && !gameManager.IsPlayerTurn())
        //{
        //    Debug.Log("Registered a move, but it was blocked (not playerTurn).");
        //}

        // regardless of if the logic point moved, the sprite moves towards the logic point
        transform.position = Vector3.MoveTowards(transform.position, logicPoint.position, moveSpeed * Time.deltaTime);
    }

    // Move Function - controls the position of the logicPoint, checking it against the walkable grid
    void Move(Vector2Int move)
    {
        // Debug.Log($"Movement was {move}");
        // normalize movement to one orthogonal direction
        if (move.x != 0)
        {
            move.y = 0;
        }
        // Debug.Log($"Movement is {move}");

        // see if the tile exists and is empty
        Vector3Int targetTile = Vector3Int.FloorToInt(logicPoint.position + new Vector3(move.x, move.y, 0));
        // Debug.Log($"targetTile is {targetTile}; thing on targetTile is {gameManager.gridManager.grid[targetTile].thingOnTile}");

        float skipTurnCheck = Random.Range(0f,1f);

        if (gameManager.gridManager.grid.ContainsKey(targetTile))
        {
            // Debug.Log("Inside the condition (BAD)");
            // Debug.Log($"Thing on target tile {targetTile} is {gameManager.gridManager.grid[targetTile].thingOnTile}");
            switch (gameManager.gridManager.grid[targetTile].thingOnTile)
            {
                case Things.Nothing:
                    // animation handler will handle the animation
                    switch ((move.x, move.y))
                    {
                        case (0, 1):
                            animManager.WalkingN = true;
                            break;
                        case (1, 0):
                            animManager.WalkingE = true;
                            break;
                        case (0, -1):
                            animManager.WalkingS = true;
                            break;
                        case (-1, 0):
                            animManager.WalkingW = true;
                            break;
                    }

                    // update the things on the tiles we're moving between
                    Vector3Int oldTile = Vector3Int.FloorToInt(logicPoint.position);

                    // Debug.Log($"Old Tile: {oldTile}, ThingOnTile: {gameManager.gridManager.grid[oldTile].thingOnTile}");

                    gameManager.gridManager.grid[Vector3Int.FloorToInt(logicPoint.position)].thingOnTile = Things.Nothing;
                    // Debug.Log($"Thing on tile {Vector3Int.FloorToInt(logicPoint.position)} assigned: {gameManager.gridManager.grid[Vector3Int.FloorToInt(logicPoint.position)].thingOnTile}");

                    // move the player
                    logicPoint.position += new Vector3(move.x, move.y, 0);

                    gameManager.gridManager.grid[Vector3Int.FloorToInt(logicPoint.position)].thingOnTile = Things.Player;
                    // Debug.Log($"Thing on tile {Vector3Int.FloorToInt(logicPoint.position)} assigned: {gameManager.gridManager.grid[Vector3Int.FloorToInt(logicPoint.position)].thingOnTile}");

                    // Debug.Log($"Old Tile: {oldTile}, ThingOnTile: {gameManager.gridManager.grid[oldTile].thingOnTile}");
                    // Debug.Log($"Current Tile: {Vector3Int.FloorToInt(logicPoint.position)}, ThingOnTile: {gameManager.gridManager.grid[Vector3Int.FloorToInt(logicPoint.position)].thingOnTile}");

                    // recalculate the distances from the player
                    gameManager.gridManager.CalculatePlayerDistances();

                    // IF WE INSERT A SKIP TURN CHANCE
                    // insert if-else block here with random

                    // start the enemies' turns
                    // Debug.Log("Player chose to move; starting enemy turn");

                    // see if we skip the turn
                    if( skipTurnCheck < skipTurnChance )
                    {
                        gameManager.StartPlayerTurn();
                    }
                    else
                    {
                        gameManager.StartEnemyTurn();
                    }
                    break;
                case Things.Enemy:
                    StartCoroutine(Attack(targetTile));

                    switch ((move.x, move.y))
                    {
                        case (0, 1):
                            animManager.Attack(animationDirection.North);
                            break;
                        case (1, 0):
                            animManager.Attack(animationDirection.East);
                            break;
                        case (0, -1):
                            animManager.Attack(animationDirection.South);
                            break;
                        case (-1, 0):
                            animManager.Attack(animationDirection.West);
                            break;
                    }
                    // Debug.Log("Player chose to attack; starting enemy turn");
                    
                    if (skipTurnCheck < skipTurnChance)
                    {
                        gameManager.StartPlayerTurn();
                    }
                    else
                    {
                        gameManager.StartEnemyTurn();
                    }
                    break;
                case Things.Interactable:
                    GameObject interactable = gameManager.registry.GetPOIAtPosition(targetTile);
                    IPOI poi = interactable.GetComponent<IPOI>();
                    poi.Interact();
                    // Debug.Log("Player chose to interact; starting enemy turn");
                    
                    if (skipTurnCheck < skipTurnChance)
                    {
                        gameManager.StartPlayerTurn();
                    }
                    else
                    {
                        gameManager.StartEnemyTurn();
                    }
                    break;
                default:
                    // something on tile that we can't do anything with, restart the turn to be forgiving
                    Debug.Log($"Cannot move there. Thing on tile: {gameManager.gridManager.grid[targetTile].thingOnTile}");
                    gameManager.StartPlayerTurn();
                    break;
            }
        }
        else
        {
            gameManager.StartPlayerTurn();
        }
    }

    // Attack Function
    private IEnumerator Attack(Vector3Int targetTile)
    {
        // we only call this if the tile exists, and there is an enemy on it
        IEnemyTurn enemyScript = gameManager.registry.GetEnemyAtPosition(targetTile);

        if (enemyScript == null)
        {
            yield return null;
        }

        GameObject enemy = ((MonoBehaviour)enemyScript).gameObject;
        EnemyController target = enemy.GetComponent<EnemyController>();

        // check to see if the attack crits
        float critCheck = Random.Range(0f, 1f);
        bool crit = critCheck < critChance;
        int damage = crit ? (int)(critMult * atk) : atk;

        target.animManager.Damage();
        // deal damage to the enemy
        target.hp = Mathf.Max(0, target.hp - damage);
        target.HealthBar.value = target.hp;
        // Debug.Log($"Attacked Enemy! Enemy HP: {target.hp} / {target.maxhp}");

        // if we did enough damage to kill the enemy, destroy it
        if (target.hp <= 0)
        {
            target.animManager.Defeat();
            canHeal = true;
            gameManager.hud.bandageUnused.gameObject.SetActive(true);
            gameManager.hud.bandageUsed.gameObject.SetActive(false);
            yield return new WaitForSeconds(1);
            Destroy(enemy);
        }
        else
        {
            yield return null;
        }
    }
}
