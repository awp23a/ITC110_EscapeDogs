using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using UnityEngine;
using System.Runtime.CompilerServices;
using UnityEngine.ResourceManagement.AsyncOperations;
using Unity.VisualScripting;

public enum Direction
{
    North,
    East,
    South,
    West
}

[DefaultExecutionOrder(-150)]
public class Door : MonoBehaviour, IPOI
{
    public GameManager gameManager => GameObject.Find("Canvas").GetComponent<GameManager>();
    public GameObject self => gameObject;
    public Vector2Int gridPos => Vector2Int.FloorToInt(new Vector2(transform.position.x, transform.position.y));
    public Vector2Int roomPos;
    public Direction direction;
    public List<GameObject> bossRooms;
    public IList<GameObject> rooms;
    public GameObject doorUpdate;
    private AsyncOperationHandle<IList<GameObject>> _loadHandle;

    bool activating = false;
    public int earliestBossRoom = 10;
    public int latestNonBossRooms = 20;

    private void Start()
    {
        // Debug.Log($"GameManager Found: {gameManager != null}; GameManager Registry Found: {gameManager.registry != null}");
        gameManager.registry.RegisterPOI(gameObject);
        gameManager.gridManager.grid[new Vector3Int(gridPos.x, gridPos.y, 0)].thingOnTile = Things.Interactable;
        transform.parent = null;

        // load all of the rooms
        _loadHandle = Addressables.LoadAssetsAsync<GameObject>(
            "Rooms",
            loadedAsset =>
            {
                // Debug.Log($"Loaded Asset: {loadedAsset.name}");
            }
        );
        _loadHandle.Completed += OnAllAssetsLoaded;
    }

    // when we interact with the door, figure out which room to place
    public void Interact()
    {
        if(activating)
        {
            return;
        }

        activating = true;

        // Debug.Log("Interacting with Door!");
        // bool[] exits = new bool[4]; // we use this to store which exits are forced
        Vector2Int doorExit = Vector2Int.zero;
        switch(direction)
        {
            case Direction.North:
                doorExit = Vector2Int.up;
                break;
            case Direction.East:
                doorExit = Vector2Int.right;
                break;
            case Direction.South:
                doorExit = Vector2Int.down;
                break;
            case Direction.West:
                doorExit = Vector2Int.left;
                break;
        }

        // this is the room coordinates of the room we're placing (large grid)
        Vector2Int placeRoomPos = roomPos + doorExit;

        // if the room already exists, then we skip the generation
        if ( !gameManager.registry.rooms.ContainsKey(placeRoomPos) )
        {
            bool[] tmpExits = { false, false, false, false };
            gameManager.registry.rooms.Add(placeRoomPos, tmpExits);

            // first see if we should generate a boss room (if we can)
            int bossRoomSpawnBelow = gameManager.registry.rooms.Count - earliestBossRoom;
            int bossRoomCheck = UnityEngine.Random.Range(0, latestNonBossRooms - earliestBossRoom);
            bool breakFurther = false;
            GameObject pickedRoom = null;

            Debug.Log($"Boss Room Can Spawn: {!gameManager.registry.bossRoomSpawned && gameManager.registry.rooms.Count - earliestBossRoom >= 0}; Current Rooms: {gameManager.registry.rooms.Count} ;  Random Range: {0}, {latestNonBossRooms - earliestBossRoom}\n" +
                $"Check: {bossRoomCheck} <= {gameManager.registry.rooms.Count - earliestBossRoom}; returned {bossRoomCheck <= gameManager.registry.rooms.Count - earliestBossRoom}");

            if (!gameManager.registry.bossRoomSpawned && bossRoomCheck <= bossRoomSpawnBelow)
            {
                // here, we are actually generating one; check to see if we can
                foreach( GameObject room in bossRooms )
                {
                    // first, we check to see if the room would fit at the given index
                    tmpExits = room.GetComponent<GridMergeScript>().exits;
                    bool matchNBoss = !gameManager.registry.rooms.ContainsKey(placeRoomPos + Vector2Int.up) || (tmpExits[0] == gameManager.registry.rooms[placeRoomPos + Vector2Int.up][2]);
                    bool matchEBoss = !gameManager.registry.rooms.ContainsKey(placeRoomPos + Vector2Int.right) || (tmpExits[1] == gameManager.registry.rooms[placeRoomPos + Vector2Int.right][3]);
                    bool matchSBoss = !gameManager.registry.rooms.ContainsKey(placeRoomPos + Vector2Int.down) || (tmpExits[2] == gameManager.registry.rooms[placeRoomPos + Vector2Int.down][0]);
                    bool matchWBoss = !gameManager.registry.rooms.ContainsKey(placeRoomPos + Vector2Int.left) || (tmpExits[3] == gameManager.registry.rooms[placeRoomPos + Vector2Int.left][1]);
                    // we don't care if this seals off the map, as it has an exit

                    // if all are true, then break and use this room; otherwise, check the other rooms
                    if( matchNBoss && matchEBoss && matchSBoss && matchWBoss )
                    {
                        pickedRoom = room;
                        breakFurther = true;
                        break;
                    }

                    Debug.Log("No boss room fit.");
                }

                if( breakFurther )
                {
                    Debug.Log("We have a matching boss room");
                    gameManager.registry.bossRoomSpawned = true;
                    GameObject newBossRoom = Instantiate(pickedRoom, 16 * (new Vector3(roomPos.x, roomPos.y, 0) + new Vector3(doorExit.x, doorExit.y, 0)), transform.rotation);
                    GridMergeScript retrieveBoss = newBossRoom.GetComponent<GridMergeScript>();

                    switch (direction)
                    {
                        case Direction.North:
                            retrieveBoss.entry = EntryDirection.South;
                            break;
                        case Direction.East:
                            retrieveBoss.entry = EntryDirection.West;
                            break;
                        case Direction.South:
                            retrieveBoss.entry = EntryDirection.North;
                            break;
                        case Direction.West:
                            retrieveBoss.entry = EntryDirection.East;
                            break;
                    }

                    retrieveBoss.placeRoomPos = placeRoomPos;

                    gameManager.registry.rooms[placeRoomPos] = retrieveBoss.exits;

                    Instantiate(doorUpdate, transform.position, transform.rotation);

                    // clear the door
                    Destroy(gameObject);

                    return;
                }
            }

            tmpExits = new bool[] { false, false, false, false };
            int randomRoomNum = UnityEngine.Random.Range(0, rooms.Count);
            List<GameObject> tmpRooms = new();

            foreach( GameObject room in rooms )
            {
                tmpRooms.Add(room);
            }

            // while the room doesn't fit the required specifications, keep randomizing
            // spec 1: the doors fit the surrounding doors
            // spec 2: if this is the last "open" tile, then it must have one door in addition to spec 1            
            // now the room is placed, call the update function, treating it as if it has no doors
            // if it's 0, then force a door
            Vector2Int[] Directions =
            {
                Vector2Int.up,
                Vector2Int.right,
                Vector2Int.down,
                Vector2Int.left
            };
            
            bool forceDoor = gameManager.registry.exteriorExits() == 0;

            tmpExits = tmpRooms[randomRoomNum].GetComponent<GridMergeScript>().exits;
            bool matchN = !gameManager.registry.rooms.ContainsKey(placeRoomPos + Vector2Int.up) || ( tmpExits[0] == gameManager.registry.rooms[placeRoomPos + Vector2Int.up][2] );
            bool matchE = !gameManager.registry.rooms.ContainsKey(placeRoomPos + Vector2Int.right) || ( tmpExits[1] == gameManager.registry.rooms[placeRoomPos + Vector2Int.right][3] );
            bool matchS = !gameManager.registry.rooms.ContainsKey(placeRoomPos + Vector2Int.down) || ( tmpExits[2] == gameManager.registry.rooms[placeRoomPos + Vector2Int.down][0] );
            bool matchW = !gameManager.registry.rooms.ContainsKey(placeRoomPos + Vector2Int.left) || ( tmpExits[3] == gameManager.registry.rooms[placeRoomPos + Vector2Int.left][1] );
            int tmpExitCounts = 0;
            int surroundRooms = 0;

            foreach( Vector2Int direction in Directions )
            {
                if( gameManager.registry.rooms.ContainsKey(placeRoomPos + direction))
                    surroundRooms++;
            }
            foreach(bool direction in tmpExits)
            {
                if ( direction )
                    tmpExitCounts++;
            }

            // Debug.Log($"Necessary Exits: {surroundRooms}; Random Exits: {4 - surroundRooms}; Picked Room Exits: {tmpExitCounts}");

            while ( !(matchN && matchE && matchS && matchW) || ( forceDoor && tmpExitCounts <= surroundRooms ) || ( !forceDoor && tmpExitCounts < surroundRooms ) )
            {

                tmpRooms.RemoveAt(randomRoomNum);
                if (tmpRooms.Count <= 0)
                {
                    Debug.Log($"No rooms fit.; Needed Exits | North: {(gameManager.registry.rooms.ContainsKey(placeRoomPos + Vector2Int.up) ? matchN : "Any")} | East: {(gameManager.registry.rooms.ContainsKey(placeRoomPos + Vector2Int.right) ? matchE : "Any")} | South: {(gameManager.registry.rooms.ContainsKey(placeRoomPos + Vector2Int.down) ? matchS : "Any")} | North: {(gameManager.registry.rooms.ContainsKey(placeRoomPos + Vector2Int.left) ? matchW : "Any")}");
                    return;
                }
                // if we're in this loop, then the room doesn't fit; re-randomize
                randomRoomNum = UnityEngine.Random.Range(0, tmpRooms.Count);

                // recalculate everything that was based on the random room selected
                tmpExits = tmpRooms[randomRoomNum].GetComponent<GridMergeScript>().exits;
                matchN = !gameManager.registry.rooms.ContainsKey(placeRoomPos + Vector2Int.up) || (tmpExits[0] == gameManager.registry.rooms[placeRoomPos + Vector2Int.up][2]);
                matchE = !gameManager.registry.rooms.ContainsKey(placeRoomPos + Vector2Int.right) || (tmpExits[1] == gameManager.registry.rooms[placeRoomPos + Vector2Int.right][3]);
                matchS = !gameManager.registry.rooms.ContainsKey(placeRoomPos + Vector2Int.down) || (tmpExits[2] == gameManager.registry.rooms[placeRoomPos + Vector2Int.down][0]);
                matchW = !gameManager.registry.rooms.ContainsKey(placeRoomPos + Vector2Int.left) || (tmpExits[3] == gameManager.registry.rooms[placeRoomPos + Vector2Int.left][1]);
                tmpExitCounts = 0;

                foreach (bool direction in tmpExits)
                {
                    if (direction)
                        tmpExitCounts++;
                }
            }

            // once we're out of the loop, instantiate the room we picked

            GameObject newRoom = Instantiate(tmpRooms[randomRoomNum], 16 * (new Vector3(roomPos.x,roomPos.y,0) + new Vector3(doorExit.x,doorExit.y,0)), transform.rotation);
            GridMergeScript retrieve = newRoom.GetComponent<GridMergeScript>();

            switch(direction)
            {
                case Direction.North:
                    retrieve.entry = EntryDirection.South;
                    break;
                case Direction.East:
                    retrieve.entry = EntryDirection.West;
                    break;
                case Direction.South:
                    retrieve.entry = EntryDirection.North;
                    break;
                case Direction.West:
                    retrieve.entry = EntryDirection.East;
                    break;
            }

            retrieve.placeRoomPos = placeRoomPos;

            gameManager.registry.rooms[placeRoomPos] = retrieve.exits;
        }

        // place the doorUpdate to update the surrounding walls
        Instantiate(doorUpdate, transform.position, transform.rotation);


        // clear the door
        Destroy(gameObject);
    }

    void OnAllAssetsLoaded( AsyncOperationHandle<IList<GameObject>> handle )
    {
        if( handle.Status == AsyncOperationStatus.Succeeded )
        {
            rooms = handle.Result;
            // Debug.Log($"Loaded {rooms.Count} assets.");
        }
        else
        {
            // Debug.Log("Failed to load assets.");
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
