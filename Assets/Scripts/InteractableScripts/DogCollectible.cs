using UnityEngine;
using UnityEngine.UI;

public class DogCollectible : MonoBehaviour, IPOI
{
    public GameManager gameManager => GameObject.Find("Canvas").GetComponent<GameManager>();
    public GameObject self => gameObject;
    public GameObject inventoryItem;
    public GameObject parentOfItems;
    public InventoryManager im;
    public Sprite savedImage;
    public Vector2Int gridPos => Vector2Int.FloorToInt(new Vector2(transform.position.x, transform.position.y));
    bool activating = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        im = GameObject.Find("Inventory").GetComponent<InventoryManager>();
        parentOfItems = GameObject.Find("Items");

        // on start, register this poi with its position
        gameManager.registry.RegisterPOI(gameObject);
        gameManager.gridManager.grid[new Vector3Int(gridPos.x, gridPos.y, 0)].thingOnTile = Things.Interactable;
        transform.parent = null;
    }

    public void Interact()
    {
        if (activating || im.buffsStored >= 20)
        {
            return;
        }

        GameObject item = Instantiate(inventoryItem);
        item.transform.parent = parentOfItems.transform;
        item.GetComponent<RectTransform>().position = new Vector3(550, 100, 0);
        item.GetComponent<InventoryItem>().setSpriteImage(savedImage);
        item.GetComponent<RectTransform>().localScale = new Vector3(1,1,1);

        // open the inventory on collect
        gameManager.player.isInInventory = true;
        im.gameObject.GetComponent<Canvas>().enabled = true;
        im.gameObject.GetComponent<GraphicRaycaster>().enabled = true;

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
