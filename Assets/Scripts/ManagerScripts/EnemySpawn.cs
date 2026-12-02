using UnityEngine;

[DefaultExecutionOrder(0)]
public class EnemySpawn : MonoBehaviour
{
    public GameObject enemy;

    private void Awake()
    {
        // on creation (since this is a prefab), spawn the enemy, then destroy self
        GameObject spawnedEnemy = Instantiate(enemy, transform.position, transform.rotation);
        spawnedEnemy.transform.parent = null;
        Destroy(gameObject);

    }
}
