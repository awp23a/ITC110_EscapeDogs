using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using UnityEngine;
using System.Runtime.CompilerServices;
using UnityEngine.ResourceManagement.AsyncOperations;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-150)]
public class DoorTutorialEnd : MonoBehaviour, IPOI
{
    public GameManager gameManager => GameObject.Find("Canvas").GetComponent<GameManager>();
    public GameObject self => gameObject;
    public Vector2Int gridPos => Vector2Int.FloorToInt(new Vector2(transform.position.x, transform.position.y));
    bool activating = false;
    PlayerController player;


    private void Start()
    {
        // Debug.Log($"GameManager Found: {gameManager != null}; GameManager Registry Found: {gameManager.registry != null}");
        gameManager.registry.RegisterPOI(gameObject);
        gameManager.gridManager.grid[new Vector3Int(gridPos.x, gridPos.y, 0)].thingOnTile = Things.Interactable;
        transform.parent = null;
        player = GameObject.Find("Mordue").GetComponent<PlayerController>();
    }

    public void Interact()
    {
        if (activating)
        {
            return;
        }

        activating = true;

        if( !player.canHeal )
        {
            // move to the HUB scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);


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
