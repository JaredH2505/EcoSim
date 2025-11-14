using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class InWorldItem : MonoBehaviour, Interactable
{
    public ItemDefinition itemDetail;
    [SerializeField] private GameObject artObject;


    private void Awake()
    {
        artObject.GetComponent<SpriteRenderer>().sprite = itemDetail.Icon;
        SetPositionAndSnapToTile(new Vector2(transform.position.x, transform.position.y));
    }

    //Snap item to be aligned with tile grid
    private void SetPositionAndSnapToTile(Vector2 position)
    {
        position.x = Mathf.Floor(position.x) + 0.5f;
        position.y = Mathf.Floor(position.y) + 0.5f;
        transform.position = position;
    }

    public void Interact(Transform initator)
    {
        //Debug.Log("Interact detected");
        //StoredItem item = new StoredItem();
        //item.Details = itemDetail;
        bool result = PlayerInventory.Instance.AddInventoryItemFirstOpen(itemDetail);
        if(result)
        {
            Destroy(gameObject);
        }
    }

    public void SetupItemDrop(ItemDefinition definition)
    {
        itemDetail = definition;
        artObject.GetComponent<SpriteRenderer>().sprite = definition.Icon;

    }

}
