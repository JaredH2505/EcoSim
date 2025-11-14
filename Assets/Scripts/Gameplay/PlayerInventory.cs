using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;


//Based on https://gamedev-resources.com/code-the-grid-based-inventory-system-grid-series-part-2/
public sealed class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory Instance;


    private VisualElement root;
    private VisualElement inventoryGrid;
    private Label currencyLabel;

    private static Label itemDetailHeader;
    private static Label itemDetailBody;
    private static Label itemDetailPrice;
    private bool isInventoryReady;
    public static Dimensions SlotDimension { get; private set; }
    public Dimensions InventoryDimensions;

    public List<InventoryItem> inventory = new List<InventoryItem>();
    public ItemDefinition[,] inv;
    public ItemDefinition test;
    public int currencyAmt = 0;


    private VisualElement telegraph;

    //Events trigger when inventory is shown and hidden
    public event Action OnShowInventory;
    public event Action OnHideInventory;

    //Referene to Input controler
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private GameObject inventroyUIGameObject;
    private Button dropButton;

    private bool isInventoryOpen = true;
    int state = 1;

    private void ConfigureInventoryTelegraph()
    {
        telegraph = new VisualElement
        {
            name = "Telegraph",
            style =
        {
            position = Position.Absolute,
            visibility = Visibility.Hidden
        }
        };
        telegraph.AddToClassList("slot-icon-highlighted");
        inventoryGrid.Add(telegraph);
    }

    private static void SetItemPosition(VisualElement element, Vector2 vector)
    {
        element.style.left = vector.x;
        element.style.top = vector.y;
    }

    

    private async void Configure()
    {
        root = GetComponentInChildren<UIDocument>().rootVisualElement;
        inventoryGrid = root.Q<VisualElement>("Grid");
        VisualElement itemDetails = root.Q<VisualElement>("ItemDetails");
        itemDetailHeader = itemDetails.Q<Label>("FriendlyName");
        itemDetailBody = itemDetails.Q<Label>("Description");
        itemDetailPrice = itemDetails.Q<Label>("SellPrice");
        dropButton = itemDetails.Q<Button>("btn_Drop");
        dropButton.clicked += DropClicked;
        currencyLabel = root.Q<Label>("Currency_Value");
        ConfigureInventoryTelegraph();
        await UniTask.WaitForEndOfFrame(this);
        ConfigureSlotDimensions();
        isInventoryReady = true;
    }
    private void ConfigureSlotDimensions()
    {
        VisualElement firstSlot = inventoryGrid.Children().First();
        SlotDimension = new Dimensions
        {
            Width = Mathf.RoundToInt(firstSlot.worldBound.width),
            Height = Mathf.RoundToInt(firstSlot.worldBound.height)
        };
    }
    public static void UpdateItemDetails(ItemDefinition item)
    {
        itemDetailHeader.text = item.FriendlyName;
        itemDetailBody.text = item.Description;
        itemDetailPrice.text = EcoSimBridge.GetItemPrice(item).ToString();
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Configure();
        }
        else if (Instance != this)
        {
            Destroy(this);
        }
        inv =  new ItemDefinition[InventoryDimensions.Width, InventoryDimensions.Height];
        foreach(InventoryItem item in inventory)
        {
            inv[item.X, item.Y] = item.itemData;
        }
    }
    private void Start() => LoadInventory();

    private async void LoadInventory()
    {
        await UniTask.WaitUntil(() => isInventoryReady);
        if(state ==0)
        {
            //foreach (StoredItem loadedItem in StoredItems)
            //{
            //    ItemVisual inventoryItemVisual = new ItemVisual(loadedItem.Details, ShowPlacementTarget, ItemPlaced);

            //    AddItemToInventoryGrid(inventoryItemVisual);

            //    bool inventoryHasSpace = await GetPositionForItem(inventoryItemVisual);

            //    if (!inventoryHasSpace)
            //    {
            //        Debug.Log("No space - Cannot pick up the item");
            //        RemoveItemFromInventoryGrid(inventoryItemVisual);
            //        continue;
            //    }

            //    ConfigureInventoryItem(loadedItem, inventoryItemVisual);
            //    if (GameplayManager.Instance.State == GameplayManager.GameState.Standard)
            //    {
            //        inventoryItemVisual.HideItem();
            //    }
            //}
        }
        else
        {
            for(int i = 0; i < InventoryDimensions.Height; i++)
            {
                for(int j =0;j < InventoryDimensions.Width; j++)
                {
                    if (inv[j,i] != null)
                    {
                        SpawnItemVisual(inv[j,i],j,i);
                    }
                }
            }
        }
       
    }

    
    

    public void DoUpdate()
    {
        if (playerInput.actions["Inventory"].triggered && isInventoryOpen)
        {
            HideInventory();
        }
        if (playerInput.actions["Interact"].triggered)
        {
            AddInventoryItemFirstOpen(test);
        }
    }


    private void SpawnItemVisual(ItemDefinition item, int X, int Y)
    {
        ItemVisual visual = new ItemVisual(item, ShowInventoryTarget, ItemPlaced);
        if(root.style.visibility == Visibility.Hidden)
        {
            visual.style.visibility = Visibility.Hidden;
        }
        else
        {
            visual.style.visibility = Visibility.Visible;

        }
        visual.style.position = Position.Absolute;
        visual.style.top = Y * 150;
        visual.style.left = X * 150;
        inventoryGrid.Add(visual);
    }

    private void DropClicked()
    {
        Debug.Log("Drop button clicked");
    }

    //TODO:: Review to see if this needs to be shifted to be zero indexed
    public bool RemoveInventoryItem(Vector2 position)
    {
        int x = Mathf.RoundToInt(position.x / 150);
        int y = Mathf.RoundToInt(position.y / 150);
        return RemoveInventoryItem(x, y);
    }

    public bool RemoveInventoryItem(int x, int y)
    {
        if(x <0 || y < 0 || x> InventoryDimensions.Width || y > InventoryDimensions.Height)
        {
            return false;
        }

        if (inv[x,y] != null)
        {
            inv[x,y] = null;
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

        if (inv[x, y] == null)
        {
            inv[x, y] = item;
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
        int x =-1, y = -1;
        for(int i = 0; i <InventoryDimensions.Height; i++)
        {
            for(int j = 0; j <InventoryDimensions.Width; j++)
            {
                if (inv[j,i] == null)
                {
                    //Empty Spot found
                    x = j;
                    y = i;
                    break;
                }
            }
            if(x != -1 && y != -1)
            {
                break;
            }
        }
        if(x == -1 || y == -1)
        {
            return false;
        }

        //Add item to inventory
        inv[x, y] = item;

        //Spawn Item visual
        SpawnItemVisual(item, x, y);

        return true;
    }

    public (bool canPlace, Vector2 position) ShowInventoryTarget(ItemVisual draggedItem)
    {
        int currentX = Mathf.RoundToInt(draggedItem.localBound.xMax / 150) - 1;
        int currentY = Mathf.RoundToInt(draggedItem.localBound.yMax / 150) - 1;
        //Debug.Log($"CX:{currentX} CY:{currentY}");
        //This checks if the item is being draggind inside of its own grid
        if (currentX <0 || currentX >= InventoryDimensions.Width || currentY < 0 || currentY >= InventoryDimensions.Height)
        {
            telegraph.style.visibility = Visibility.Hidden;
            return (canPlace: false, position: Vector2.zero);
        }

        //Get the target Slot
        VisualElement targetSlot = inventoryGrid.Children().Where(x =>
            x.layout.Overlaps(draggedItem.layout) && x != draggedItem).OrderBy(x =>
            Vector2.Distance(x.worldBound.position,
            draggedItem.worldBound.position)).First();

        //Set telegraph up for the target slot
        telegraph.style.width = draggedItem.style.width;
        telegraph.style.height = draggedItem.style.height;
        SetItemPosition(telegraph, new Vector2(targetSlot.layout.position.x,
            targetSlot.layout.position.y));
        telegraph.style.visibility = Visibility.Visible;
        //Check for overlaping
        if (inv[currentX,currentY] != null)
        {
            telegraph.style.visibility = Visibility.Hidden;
            return (canPlace: false, position: Vector2.zero);
        }
        int tarX = currentX * 150;
        int tarY = currentY * 150;
        VisualElement parentObj = draggedItem.parent;
        float finalX = parentObj.worldBound.position.x + tarX;
        float finalY = parentObj.worldBound.position.y + tarY;
        //Debug.Log($"X:{finalX}, Y:{finalY}");
        //Update Inv 
        int orgX = Mathf.RoundToInt(draggedItem.originalPosition.x/150);
        int orgY = Mathf.RoundToInt(draggedItem.originalPosition.y / 150);
        return (canPlace: true, new Vector2(finalX,finalY));
        //return (canPlace: true, targetSlot.worldBound.position);
    }

    public void printInv()
    {
        Debug.Log("\n Inv \n");
        for(int i =0;i< InventoryDimensions.Height;i++)
        {
            string row = "";
            for(int j =0;j< InventoryDimensions.Width;j++)
            {
                if (inv[j,i] != null)
                {
                    row += ", x ";
                }
                else
                {
                    row += ", 0 ";
                }
            }
            Debug.Log(row);
        }
    }

    public void ItemPlaced(ItemVisual itemVisual)
    {
        //printInv();
        int endX = Mathf.RoundToInt(itemVisual.localBound.xMax / 150) - 1;
        int endY = Mathf.RoundToInt(itemVisual.localBound.yMax / 150) - 1;
        int startX = Mathf.RoundToInt(itemVisual.originalPosition.x / 150);
        int startY = Mathf.RoundToInt(itemVisual.originalPosition.y / 150);
        //Debug.Log($"SX:{startX} SY:{startY} EX:{endX} EY:{endY}");
        //Debug.Log($"SX:{startX} SY:{startY} inv[SX,SY]:{inv[startX, startY]}");
        //Debug.Log($"EX:{endX} EY:{endY} inv[EX,EY]:{inv[endX, endY]}");
        //inv[endX, endY] = inv[startX, startY];
        //inv[startX, startY] = null;
        AddInventoryItemAtPosition(endX, endY, inv[startX, startY]);
        RemoveInventoryItem(startX, startY);

        //Debug.Log("Moving Item");
        //Debug.Log($"SX:{startX} SY:{startY} inv[SX,SY]:{inv[startX, startY]}");
        //Debug.Log($"EX:{endX} EY:{endY} inv[EX,EY]:{inv[endX, endY]}");
    }


    public void HideInventory()
    {
        if (isInventoryOpen)
        {
            //gameObject.SetActive(false);
            root.style.visibility = Visibility.Hidden;
            OnHideInventory.Invoke();
            isInventoryOpen = false;
            telegraph.style.visibility = Visibility.Hidden;
            List<VisualElement> elementsToRemove = new List<VisualElement>();
            foreach (VisualElement item in inventoryGrid.Children())
            {
                if (item is ItemVisual)
                {
                    elementsToRemove.Add(item);
                }
            }
            foreach(VisualElement ele in elementsToRemove)
            {
                ele.RemoveFromHierarchy();
            }
        }
    }
    public void ShowInventory()
    {
        if (!isInventoryOpen)
        {
            //gameObject.SetActive(true);
            //LoadInventory();
            root.style.visibility = Visibility.Visible;
            OnShowInventory.Invoke();
            isInventoryOpen = true;
            currencyLabel.text = $"${currencyAmt}";
            telegraph.style.visibility = Visibility.Visible;
            //Loop over items in player Inventory and spawn Trade Item visuals
            for (int i = 0; i < InventoryDimensions.Width; i++)
            {
                for (int j = 0; j < InventoryDimensions.Height; j++)
                {
                    if (inv[i, j] != null)
                    {
                        SpawnItemVisual(inv[i, j], i, j);
                    }
                }
            }
        }

    }


    /*
     * 
     * private void AddItemToInventoryGrid(VisualElement item) => inventoryGrid.Add(item);
     * public (bool canPlace, Vector2 position) ShowPlacementTarget(ItemVisual draggedItem)
    {
        if (!inventoryGrid.layout.Contains(new Vector2(draggedItem.localBound.xMax,
            draggedItem.localBound.yMax)))
        {
            telegraph.style.visibility = Visibility.Hidden;
            return (canPlace: false, position: Vector2.zero);
        }
        VisualElement targetSlot = inventoryGrid.Children().Where(x =>
            x.layout.Overlaps(draggedItem.layout) && x != draggedItem).OrderBy(x =>
            Vector2.Distance(x.worldBound.position,
            draggedItem.worldBound.position)).First();
        telegraph.style.width = draggedItem.style.width;
        telegraph.style.height = draggedItem.style.height;
        SetItemPosition(telegraph, new Vector2(targetSlot.layout.position.x,
            targetSlot.layout.position.y));
        telegraph.style.visibility = Visibility.Visible;
        var overlappingItems = StoredItems.Where(x => x.RootVisual != null &&
            x.RootVisual.layout.Overlaps(telegraph.layout)).ToArray();
        if (overlappingItems.Length > 1)
        {
            telegraph.style.visibility = Visibility.Hidden;
            return (canPlace: false, position: Vector2.zero);
        }
        return (canPlace: true, targetSlot.worldBound.position);
    }
     * 
     * private async Task<bool> GetPositionForItem(VisualElement newItem)
    {
        for (int y = 0; y < InventoryDimensions.Height; y++)
        {
            for (int x = 0; x < InventoryDimensions.Width; x++)
            {
                //try position
                SetItemPosition(newItem, new Vector2(SlotDimension.Width * x,
                    SlotDimension.Height * y));
                await UniTask.WaitForEndOfFrame(this);
                StoredItem overlappingItem = StoredItems.FirstOrDefault(s =>
                    s.RootVisual != null &&
                    s.RootVisual.layout.Overlaps(newItem.layout));
                //Nothing is here! Place the item.
                if (overlappingItem == null)
                {
                    return true;
                }
            }
        }
        return false;
    }
     * 
     * private void RemoveItemFromInventoryGrid(VisualElement item) => inventoryGrid.Remove(item);

    private static void ConfigureInventoryItem(StoredItem item, ItemVisual visual)
    {
        item.RootVisual = visual;
        visual.style.visibility = Visibility.Visible;
    }
     * 
     * public async Task AddItemAsync(StoredItem item)
    {
        StoredItems.Add(item);
        ItemVisual inventoryItemVisual = new ItemVisual(item.Details, ShowPlacementTarget, ItemPlaced);

        AddItemToInventoryGrid(inventoryItemVisual);

        bool inventoryHasSpace = await GetPositionForItem(inventoryItemVisual);

        if (!inventoryHasSpace)
        {
            Debug.Log("No space - Cannot pick up the item");
            RemoveItemFromInventoryGrid(inventoryItemVisual);
            return;
        }

        ConfigureInventoryItem(item, inventoryItemVisual);
        item.RootVisual.style.visibility = Visibility.Hidden;

    }
     */
}
