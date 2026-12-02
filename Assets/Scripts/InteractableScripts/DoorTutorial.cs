using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using UnityEngine;
using System.Runtime.CompilerServices;
using UnityEngine.ResourceManagement.AsyncOperations;
using Unity.VisualScripting;

[DefaultExecutionOrder(-150)]
public class DoorTutorial : MonoBehaviour, IPOI
{
    public GameManager gameManager => GameObject.Find("Canvas").GetComponent<GameManager>();
    public GameObject self => gameObject;
    public Vector2Int gridPos => Vector2Int.FloorToInt(new Vector2(transform.position.x, transform.position.y));
    public GameObject doorUpdate;

    public int roomToPlaceHeight;
    public GameObject roomToPlace;
    private AsyncOperationHandle<IList<GameObject>> _loadHandle;

    bool activating = false;

    private void Start()
    {
        // Debug.Log($"GameManager Found: {gameManager != null}; GameManager Registry Found: {gameManager.registry != null}");
        gameManager.registry.RegisterPOI(gameObject);
        gameManager.gridManager.grid[new Vector3Int(gridPos.x, gridPos.y, 0)].thingOnTile = Things.Interactable;
        transform.parent = null;
    }

    // when we interact with the door, figure out which room to place
    public void Interact()
    {
        if(activating)
        {
            return;
        }

        activating = true;

        // find the position to place the room prefab at
        // from the door's position, we move up room height / 2, floored
        // the door should already be centered
        Vector3Int pos = new Vector3Int(gridPos.x + 1, gridPos.y + (int)(roomToPlaceHeight / 2) + 2, 0);

        // place the given prefab
        Instantiate(roomToPlace, pos, transform.rotation);

        // place the doorUpdate to update the surrounding walls
        Instantiate(doorUpdate, transform.position, transform.rotation);


        // clear the door
        Destroy(gameObject);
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
