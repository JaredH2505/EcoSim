using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCInventory : MonoBehaviour
{
    [SerializeField]
    private List<InventoryItem> ItemFromInspector = new List<InventoryItem>();
    public ItemDefinition[,] Inventory;
    public Dimensions InventoryDimensions;
    public int currencyAmt = 0;
    private void Awake()
    {
        Inventory = new ItemDefinition[InventoryDimensions.Width, InventoryDimensions.Height];
        foreach (InventoryItem item in ItemFromInspector)
        {
            Inventory[item.X, item.Y] = item.itemData;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool RemoveInventoryItem(Vector2 position)
    {
        int x = Mathf.RoundToInt(position.x / 150);
        int y = Mathf.RoundToInt(position.y / 150);
        return RemoveInventoryItem(x, y);
    }

    public bool RemoveInventoryItem(int x, int y)
    {
        if (x < 0 || y < 0 || x > InventoryDimensions.Width || y > InventoryDimensions.Height)
        {
            return false;
        }

        if (Inventory[x, y] != null)
        {
            Inventory[x, y] = null;
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool AddInventoryItemAtPosition(Vector2 position, ItemDefinition item)
    {
        int x = Mathf.RoundToInt(position.x / 150);
        int y = Mathf.RoundToInt(position.y / 150);
        return AddInventoryItemAtPosition(x, y, item);
    }

    public bool AddInventoryItemAtPosition(int x, int y, ItemDefinition item)
    {
        if (x < 0 || y < 0 || x > InventoryDimensions.Width || y > InventoryDimensions.Height)
        {
            return false;
        }

        if (Inventory[x, y] == null)
        {
            Inventory[x, y] = item;
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool AddInventoryItemFirstOpen(ItemDefinition item)
    {
        //Find the first open location
        int x = -1, y = -1;
        for (int i = 0; i < InventoryDimensions.Height; i++)
        {
            for (int j = 0; j < InventoryDimensions.Width; j++)
            {
                if (Inventory[j, i] == null)
                {
                    //Empty Spot found
                    x = j;
                    y = i;
                    break;
                }
            }
            if (x != -1 && y != -1)
            {
                break;
            }
        }
        if (x == -1 || y == -1)
        {
            return false;
        }

        //Add item to inventory
        Inventory[x, y] = item;


        return true;
    }

}
