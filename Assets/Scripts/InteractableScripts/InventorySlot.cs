using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IDropHandler
{
    public bool savedSlot;  // should the slot be saved when we die? (slots 1-5)
    public GameObject savedItem;
    public InventoryItem item;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        savedItem = null;
    }

    public void OnDrop(PointerEventData eventData)
    {
        // if the slot already has an item, swap its position with the eventdata one
        if( savedItem != null )
        {
            InventoryItem newItem = eventData.pointerDrag.GetComponent<InventoryItem>();
            savedItem.transform.position = newItem.initialPos;
            item.slot = newItem.slot;

            // if the old item had a slot, update that slot's saved item and item
            if( item.slot != null )
            {
                item.slot.savedItem = savedItem;
                item.slot.item = item;
            }
        }
        
        savedItem = eventData.pointerDrag;
        savedItem.transform.position = transform.position;
        item = savedItem.GetComponent<InventoryItem>();
        item.slot = this;
    }

    // on lose
    public void OnLose()
    {
        // if the slot is one of the saved ones, then store the item in the overall save
        if( savedSlot )
        {

        }
        // otherwise, destroy it
        else
        {
            Destroy(savedItem);
        }
    }
}
