using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[DefaultExecutionOrder(-200)]
public class GridMergeScriptBasic : MonoBehaviour
{
    public Tilemap sourceFloor;
    public Tilemap sourceWalls;
    public Tilemap targetFloor;
    public Tilemap targetWalls;
    public GridManager gridManager;
    public GameObject exitDoor;

    void Awake()
    {
        sourceFloor = transform.Find("Grid/RoomFloor").GetComponent<Tilemap>();
        Debug.Log("Found source floor!");
        sourceWalls = transform.Find("Grid/RoomWalls").GetComponent<Tilemap>();
        Debug.Log("Found source walls!");
        targetFloor = GameObject.Find("TutorialRoom1/Grid/Floor").GetComponent<Tilemap>();
        Debug.Log("Found target floor!");
        targetWalls = GameObject.Find("TutorialRoom1/Grid/Walls").GetComponent<Tilemap>();
        Debug.Log("Found target walls!");
        gridManager = GameObject.Find("Canvas").GetComponent<GridManager>();

        if (exitDoor != null)
        {
            exitDoor.transform.parent = null;
        }
    }

    // everything here happens in "Start"
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // We already have the references. Now, just combine them
        // find the boundaries of the new tilemap
        sourceFloor.CompressBounds();
        sourceWalls.CompressBounds();
        BoundsInt floorBounds = sourceFloor.cellBounds;
        BoundsInt wallBounds = sourceWalls.cellBounds;

        // here are the grids of tiles that we will need to place
        TileBase[] transferFloor = sourceFloor.GetTilesBlock(floorBounds);
        TileBase[] transferWall = sourceWalls.GetTilesBlock(wallBounds);

        // we need arrays of Vector3Int positions for the tiles
        List<TileBase> transferFloorValid = new();
        List<Vector3Int> transferFloorPositions = new();
        List<TileBase> transferWallValid = new();
        List<Vector3Int> transferWallPositions = new();

        int index = 0;
        for( int z = floorBounds.zMin; z < floorBounds.zMax; z++)
        {
            for( int y = floorBounds.yMin; y < floorBounds.yMax; y++)
            {
                for( int x = floorBounds.xMin; x < floorBounds.xMax; x++)
                {
                    if( transferFloor[index] != null)
                    {
                        // convert out of these local coords and into the target's local coords
                        Vector3Int tilePos = targetFloor.WorldToCell(sourceFloor.GetCellCenterWorld(new Vector3Int(x, y, z)));
                        transferFloorPositions.Add(tilePos);
                        transferFloorValid.Add(transferFloor[index]);
                    }
                    index++;
                }
            }
        }
        index = 0;
        for (int z = wallBounds.zMin; z < wallBounds.zMax; z++)
        {
            for (int y = wallBounds.yMin; y < wallBounds.yMax; y++)
            {
                for (int x = wallBounds.xMin; x < wallBounds.xMax; x++)
                {
                    if (transferWall[index] != null)
                    {
                        // convert out of these local coords and into the target's local coords
                        Vector3Int tilePos = targetWalls.WorldToCell(sourceWalls.GetCellCenterWorld(new Vector3Int(x, y, z)));
                        transferWallPositions.Add(tilePos);
                        transferWallValid.Add(transferWall[index]);
                    }
                    index++;
                }
            }
        }

        // Copy the tiles over
        targetFloor.SetTiles(transferFloorPositions.ToArray(), transferFloorValid.ToArray());
        targetWalls.SetTiles(transferWallPositions.ToArray(), transferWallValid.ToArray());

        gridManager.UpdateGrid(transferFloorPositions.ToArray());
        Destroy(gameObject);
    }
}
