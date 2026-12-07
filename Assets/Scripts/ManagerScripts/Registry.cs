using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;

[DefaultExecutionOrder(-250)]
public class Registry : MonoBehaviour
{
    public GameManager gameManager;
    public List<IEnemyTurn> enemies = new();   // the list containing all enemies currently in the game
    public List<GameObject> pois = new();

    // we know that the bool will be of length 4 always
    public Dictionary<Vector2Int, bool[]> rooms = new();
    public bool bossRoomSpawned = false;

    
    // REGISTRATION OF ENEMIES AND POIS
    public void RegisterEnemy(IEnemyTurn enemy)
    {
        if( !enemies.Contains(enemy) )
        {
            enemies.Add(enemy);
        }
    }
    public void UnRegisterEnemy(IEnemyTurn enemy)
    {
        if( enemies.Contains(enemy))
        {
            enemies.Remove(enemy);
        }
    }
    public void RegisterPOI(GameObject poi)
    {
        if( !pois.Contains(poi))
        {
            pois.Add(poi);
        }
    }
    public void UnregisterPOI(GameObject poi)
    {
        if (pois.Contains(poi))
        {
            pois.Remove(poi);
        }
    }

    // Allow the enemy/enemies to take their turn(s)
    public IEnumerator EnemyTurnSequence(int turns = -1)
    {
        yield return new WaitForSeconds(0.25f); // inital wait, can be adjusted

        // Debug.Log("Enemies are taking their turns");

        // If the enemy exists, have it take its turn
        foreach (IEnemyTurn enemy in enemies.ToArray())
        {
            if (enemy != null)
            {
                // if turns is -1, then have the enemies all take the number of turns based on their type
                if( turns < 0 )
                {
                    yield return enemy.TakeTurn(enemy.DefaultTurnNumber);
                }
                else
                {
                    yield return enemy.TakeTurn(turns);
                }
                    
            }
        }

        // Debug.Log("Enemies have taken their turns; handing it back to the player");

        gameManager.StartPlayerTurn(); // hand control back to the player
    }

    // Since the list is private, we need a way to hand what enemy to damage to the player
    public IEnemyTurn GetEnemyAtPosition(Vector3Int pos)
    {
        foreach( IEnemyTurn enemy in enemies)
        {
            if ( enemy.GridPosition == pos )
            {
                return enemy;
            }
        }

        return null;
    }

    public GameObject GetPOIAtPosition(Vector3Int pos)
    {
        foreach (GameObject poi in pois)
        {
            if (Vector3Int.FloorToInt(poi.transform.position) == pos)
            {
                return poi;
            }
        }

        return null;
    }

    // check the number of exterior exits that the map has
    public int exteriorExits()
    {
        // if there is only one room in the dictionary, then we know it is the starting room (count = starting room doors)
        if( rooms.Count == 1)
        {
            int earlyCount = 0;
            foreach( Vector2Int room in rooms.Keys )
            {
                foreach (bool exit in rooms[room])
                    earlyCount = exit ? earlyCount + 1 : earlyCount;
            }
            return earlyCount;
        }

        // if we make it here, then there is more than one room
        int maxX = 0;
        int maxY = 0;
        int minX = 0;
        int minY = 0;
        foreach( Vector2Int room in rooms.Keys )
        {
            maxX = room.x > maxX ? room.x : maxX;
            maxY = room.y > maxY ? room.y : maxY;
            minX = room.x < minX ? room.x : minX;
            minY = room.y < minY ? room.y : minY;
        }
        maxX++;
        maxY++;
        minX--;
        minY--;

        // now we have a big rectangle, flood fill the empty space now
        // we will end up with a minimum of 1 empty space on each side (hopefully)
        Queue<Vector2Int> exteriorQueue = new();
        List<Vector2Int> allExterior = new();
        exteriorQueue.Enqueue(new Vector2Int(minX, minY));

        Vector2Int[] Directions =
        {
            Vector2Int.up,
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right
        };

        // to flood fill, simply fill and enqueue if the key doesn't exist already
        while (exteriorQueue.Count > 0)
        {
            Vector2Int current = exteriorQueue.Dequeue();

            // first, see if we should add the current tile to the exterior list
            // if the room actually exists or if it's empty but already checked (i.e. in the list), then skip it
            if( rooms.ContainsKey(current) || allExterior.Contains(current) )
                continue;

            allExterior.Add(current);

            foreach(Vector2Int direction in Directions)
            {
                // now, we check each adjacent tile
                // if the tile is outside of the boundaries, skip it
                // otherwise, add it
                Vector2Int next = current + direction;
                if( next.x > maxX || next.y > maxY || next.x < minX || next.y < minY )
                    continue;

                exteriorQueue.Enqueue(next);
            }
        }

        // now, we just see which empty rooms are adjacent to an opening
        int count = 0;
        foreach(Vector2Int er in allExterior)
        {
            bool potentialRoom = false;
            foreach(Vector2Int direction in Directions)
            {
                int door = 0;
                if( direction.x != 0)
                    door += direction.x + 2;
                else
                    door += direction.y + 1;

                // Orig: N - 0, E - 1, S - 2, W - 3
                // Door: N - 2, E - 3, S - 0, W - 1
                // the counts line up opposite (what we need)

                Vector2Int check = er + direction;
                potentialRoom = potentialRoom || (rooms.ContainsKey(check) && rooms[check][door]);

                // Debug.Log($"Checking Room {check}, Door [{door}]\nContains {check}? {rooms.ContainsKey(check)}\nDoorExists? {rooms.ContainsKey(check) && rooms[check][door]}");
            }

            count = potentialRoom ? count + 1 : count;
        }

        return count;
    }

    // This is the enemies' first turn
    // None of them will move, and will simply plan their movements
    private IEnumerator InitialEnemyPhase()
    {
        yield return null;
        yield return EnemyTurnSequence(1);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // booleans correspond to N, E, S, W
        bool[] startRoomExits = new bool[] { true, true, false, true };
        rooms.Add(new Vector2Int(0, 0), startRoomExits);
        // Debug.Log($"There are {exteriorExits()} exterior doors");
        // Debug.Log($"Contains (0,0): {rooms.ContainsKey(new Vector2Int(0,0))}");
        gameManager = GetComponent<GameManager>();
        StartCoroutine(InitialEnemyPhase());
    }
}
