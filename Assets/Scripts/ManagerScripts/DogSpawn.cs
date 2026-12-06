using System.Linq;
using UnityEngine;

[DefaultExecutionOrder(0)]
public class DogSpawn : MonoBehaviour
{
    public GameObject[] dogs;

    private void Awake()
    {
        // on creation (since this is a prefab), spawn the dog, then destroy self
        int dogIndex = Random.Range(0, dogs.Length);
        GameObject dog = dogs[dogIndex];
        GameObject spawnedDog = Instantiate(dog, transform.position, transform.rotation);
        spawnedDog.transform.parent = null;
        Destroy(gameObject);

    }
}
