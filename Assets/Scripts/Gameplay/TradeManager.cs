using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;


/*
 * Class todo list
 * 1) Limit it show that items can only be transfered between the starting inventory and back again
 * 2) Update trade window with value of items being sold minus item purchesed
 * 3) Make trade button move the correct items around
 * 
 * or Just allow draging of items and instant selling/buying
 * and refactor UI to central trade area
 * and Update currency labels
 */

public class TradeManager : MonoBehaviour
{
    public static TradeManager Instance;
    public static Dimensions SlotDimension { get; private set; }

    private VisualElement root;
    private VisualElement NPCGrid;
    //private VisualElement TradeGrid;
    private VisualElement PlayerGrid;
    //Container_Currency
    private Label NPCCurrencyLable;
    //private Label TradeCurrencyLable;
    private Label PlayerCurrencyLable;


    private VisualElement NPCTelegraph;
    private VisualElement TradeTelegraph;
    private VisualElement PlayerTelegraph;

    //Events trigger when Trade window is shown and hidden
    public event Action OnShowTradeWindow;
    public event Action OnHideTradeWindow;

    [SerializeField] private PlayerInput playerInput;

    private bool isTradeWindowOpen = true;

    private NPCInventory npcInventory;
    private Action npcOnCloseAction;
    [SerializeField] private PlayerInventory playerInventory;

    private TradeItemVisual itemOnCursor = null;
    private TradeItemVisual itemPickedUp = null;
    private Vector2 itemPickedUpLocation = Vector2.zero;
    private VisualElement itemPickedUpGrid = null;


    private enum Transfer
    {
        P_to_N,
        N_to_P,
        S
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
        HideTradeWindow();
    }

    //Returns true if the NPC inventory is set
    public bool SetNPCInventory(NPCInventory npcInventory)
    {
        if (isTradeWindowOpen)
            return false;

        this.npcInventory = npcInventory;
        return true;
    }


    //Note:: This may be able to be reduced to one Telegraph 
    private void ConfigureTelegraph()
    {
        NPCTelegraph = new VisualElement
        {
            name = "Telegraph",
            style =
        {
            position = Position.Absolute,
            visibility = Visibility.Hidden
        }
        };
        NPCTelegraph.AddToClassList("slot-icon-highlighted");
        PlayerTelegraph = new VisualElement
        {
            name = "Telegraph",
            style =
        {
            position = Position.Absolute,
            visibility = Visibility.Hidden
        }
        };
        PlayerTelegraph.AddToClassList("slot-icon-highlighted");
        NPCGrid.Add(NPCTelegraph);
        PlayerGrid.Add(PlayerTelegraph);
    }
    private async void Configure()
    {
        root = GetComponentInChildren<UIDocument>().rootVisualElement;
        VisualElement rootNPC = root.Q<VisualElement>("NPCContainer");
        VisualElement rootTrade = root.Q<VisualElement>("TradeContainer");
        VisualElement rootPlayer = root.Q<VisualElement>("PlayerContainer");
        NPCGrid = rootNPC.Q<VisualElement>("Grid");
        NPCCurrencyLable = rootNPC.Q<VisualElement>("Container_Currency").Q<Label>("Value");
        PlayerGrid = rootPlayer.Q<VisualElement>("Grid");
        PlayerCurrencyLable = rootPlayer.Q<VisualElement>("Container_Currency").Q<Label>("Value");
        ConfigureTelegraph();
        await UniTask.WaitForEndOfFrame(this);
        ConfigureSlotDimensions();
    }

    private void ConfigureSlotDimensions()
    {
        VisualElement firstSlot = NPCGrid.Children().First();
        SlotDimension = new Dimensions
        {
            Width = Mathf.RoundToInt(firstSlot.worldBound.width),
            Height = Mathf.RoundToInt(firstSlot.worldBound.height)
        };
    }

    // Start is called before the first frame update
    void Start()
    {
    }
    

    private void OnPlace(TradeItemVisual itemVisual, bool successfull)
    {
        if(successfull)
         Debug.Log("If you are seeing this something went wrong inthe trade UI");
    }
    private void OnPickup(TradeItemVisual itemVisual)
    {
        itemPickedUpGrid = itemVisual.parent;
        itemPickedUpLocation = itemVisual.originalPosition;
        itemPickedUp = itemVisual;
        itemOnCursor = new TradeItemVisual(itemVisual.item, IsCursorValid, OnCursonPlace, OnCursonPickup, true);
        itemVisual.HideItem();
        itemOnCursor.originalPosition = itemPickedUpLocation;
        root.Add(itemOnCursor);
        itemOnCursor.style.top = itemVisual.worldBound.y;
        itemOnCursor.style.left = itemVisual.worldBound.x;
        itemOnCursor.style.visibility = Visibility.Visible;
        itemOnCursor.BringToFront();

        
    }


    private void OnCursonPickup(TradeItemVisual itemVisual)
    {

    }

    private void OnCursonPlace(TradeItemVisual itemVisual, bool successfull)
    {
        Debug.Log($"Cursor Placed an Item with s:{successfull}");
        if(successfull)
        {
            //Get target grid and inventory
            bool overNPC = NPCGrid.worldBound.Contains(new Vector2(itemVisual.worldBound.xMax, itemVisual.worldBound.yMax));
            bool overPlayer = PlayerGrid.worldBound.Contains(new Vector2(itemVisual.worldBound.xMax, itemVisual.worldBound.yMax));
            bool result = false;
            Transfer t = new();
            //Add item to new inventory
            if (overNPC)
            {
                int currentX = Mathf.RoundToInt((itemVisual.worldBound.xMax - NPCGrid.worldBound.x) / 150) - 1;
                int currentY = Mathf.RoundToInt((itemVisual.worldBound.yMax - NPCGrid.worldBound.y) / 150) - 1;
                result = npcInventory.AddInventoryItemAtPosition(currentX, currentY, itemVisual.item);
                CreateItemVisuals(itemVisual.item, currentX, currentY, NPCGrid);
                if(itemPickedUpGrid == NPCGrid)
                {
                    //Tansfer starts and ends in NPC inventory
                    t = Transfer.S;
                }
                else
                {
                    //Start with Player End in NPC
                    t = Transfer.P_to_N;
                }
            }
            else if (overPlayer)
            {
                int currentX = Mathf.RoundToInt((itemVisual.worldBound.xMax - PlayerGrid.worldBound.x) / 150) - 1;
                int currentY = Mathf.RoundToInt((itemVisual.worldBound.yMax - PlayerGrid.worldBound.y) / 150) - 1;
                result = playerInventory.AddInventoryItemAtPosition(currentX, currentY, itemVisual.item);
                CreateItemVisuals(itemVisual.item, currentX, currentY, PlayerGrid);
                npcInventory.currencyAmt += EcoSimBridge.GetItemPrice(itemVisual.item);
                if (itemPickedUpGrid == PlayerGrid)
                {
                    //Tansfer starts and ends in Player inventory
                    t = Transfer.S;
                }
                else
                {
                    //Start with NPC ends in Player
                    t = Transfer.N_to_P;
                }
            }
            
            //TODO look into way to prevent going into debt
            if(t == Transfer.P_to_N)
            {
                playerInventory.currencyAmt += EcoSimBridge.GetItemPrice(itemVisual.item);
                npcInventory.currencyAmt -= EcoSimBridge.GetItemPrice(itemVisual.item);
            }else if(t == Transfer.N_to_P)
            {
                playerInventory.currencyAmt -= EcoSimBridge.GetItemPrice(itemVisual.item);
                npcInventory.currencyAmt += EcoSimBridge.GetItemPrice(itemVisual.item);
            }

            PlayerCurrencyLable.text = $"${playerInventory.currencyAmt}";
            NPCCurrencyLable.text = $"${npcInventory.currencyAmt}";

            int pickupX = (int) itemPickedUpLocation.x/150;
            int pickupY = (int) itemPickedUpLocation.y/150;
            //Remove item from old inventory
            if(itemPickedUpGrid == NPCGrid)
            {
                npcInventory.RemoveInventoryItem(itemPickedUpLocation);

            
            }else if (itemPickedUpGrid == PlayerGrid)
            {
                playerInventory.RemoveInventoryItem(itemPickedUpLocation);
            }
            //Delete item visual
            itemPickedUp.RemoveFromHierarchy();
            root.Remove(itemOnCursor);
            itemOnCursor = null;
        }
        else
        {
            root.Remove(itemOnCursor);
            itemPickedUp.ShowItem();
            itemPickedUp.StopDrag();
            itemOnCursor = null;
            itemPickedUp = null;
            itemPickedUpGrid = null;
            itemPickedUpLocation = Vector2.zero;

        }
    }

    public (bool canPlace, Vector2 position) IsCursorValid(TradeItemVisual draggedItem)
    {
        
        Dimensions targetDimensions = new Dimensions();
        targetDimensions.Width = 0;
        targetDimensions.Height = 0;
        VisualElement targetGrid = null;
        ItemDefinition[,] targetInventory = null;
        bool overNPC = NPCGrid.worldBound.Contains(new Vector2(draggedItem.worldBound.xMax, draggedItem.worldBound.yMax));
        bool overPlayer = PlayerGrid.worldBound.Contains(new Vector2(draggedItem.worldBound.xMax, draggedItem.worldBound.yMax));
        //Set the target Grid
        if (overNPC)
        {
            targetGrid = NPCGrid;
            targetInventory = npcInventory.Inventory;
            targetDimensions = npcInventory.InventoryDimensions;
        }
        else if(overPlayer)
        {
            targetGrid = PlayerGrid;
            targetInventory = playerInventory.inv;
            targetDimensions = playerInventory.InventoryDimensions;
        }

        if (targetGrid == null)
        {
            //Not over any grid so can't place
            Debug.Log("Target null");
            return (canPlace: false, position: Vector2.zero);
        }
       
        //Debug.Log($"NPC:{overNPC} Trade:{overTrade} Player{overPlayer}");
        //This math may need to be review
        int currentX = Mathf.RoundToInt((draggedItem.worldBound.xMax - targetGrid.worldBound.x)/150) -1;
        int currentY = Mathf.RoundToInt((draggedItem.worldBound.yMax - targetGrid.worldBound.y)/150) -1;
        //Debug.Log($"CX{currentX} CY{currentY} TD-W {targetDimensions.Width} TD-H {targetDimensions.Height}");
        if(currentX <0 || currentX >= targetDimensions.Width || currentY < 0 || currentY >= targetDimensions.Height)
        {
            Debug.Log("Out of Bounds");
            return (canPlace: false, position: Vector2.zero);
        }

        //Check for overlaping
        if (targetInventory[currentX, currentY] != null)
        {
            Debug.Log("Target Occupied");
            //telegraph.style.visibility = Visibility.Hidden;
            return (canPlace: false, position: Vector2.zero);
        }
        int tarX = currentX * 150;
        int tarY = currentY * 150;
        VisualElement parentObj = targetGrid;
        float finalX = parentObj.worldBound.position.x + tarX;
        float finalY = parentObj.worldBound.position.y + tarY;
        

        //float finalX = parentObj.worldBound.position.x + tarX;
        //float finalY = parentObj.worldBound.position.y + tarY;
        return (canPlace: true, new Vector2(finalX, finalY));
        //return (canPlace: true, targetSlot.worldBound.position);
    }
    public (bool canPlace, Vector2 position) IsValidPlacment(TradeItemVisual draggedItem)
    {
        //This math may need to be review
        //Check if item is over a grid
        
        return (canPlace: true, new Vector2(0, 0));
        //return (canPlace: true, targetSlot.worldBound.position);
    }


    public void ShowTradeWindow(NPCInventory inventory, Action onClosed = null)
    {
        SetNPCInventory(inventory);
        ShowTradeWindow(onClosed);
    }

    private void ShowTradeWindow(Action onClosed = null)
    {
        npcOnCloseAction = onClosed;

        if (!isTradeWindowOpen)
        {
            root.style.visibility = Visibility.Visible;
            OnShowTradeWindow?.Invoke();
            isTradeWindowOpen = true;
            PlayerCurrencyLable.text = $"${playerInventory.currencyAmt}";
            NPCCurrencyLable.text = $"${npcInventory.currencyAmt}";

            //Loop over items in player Inventory and spawn Trade Item visuals
            for (int i=0;i<playerInventory.InventoryDimensions.Width;i++)
            {
                for(int j = 0; j < playerInventory.InventoryDimensions.Height; j++)
                {
                    if (playerInventory.inv[i,j] != null)
                    {
                        CreateItemVisuals(playerInventory.inv[i,j],i,j,PlayerGrid);
                    }
                }
            }
            //Loop over Items in NPC Inventory and spawn Trade Item visuals 
            for (int i = 0; i < npcInventory.InventoryDimensions.Width; i++)
            {
                for (int j = 0; j < npcInventory.InventoryDimensions.Height; j++)
                {
                    if (npcInventory.Inventory[i, j] != null)
                    {
                        CreateItemVisuals(npcInventory.Inventory[i, j], i, j, NPCGrid);
                    }
                }
            }

        }
    }

    private void CreateItemVisuals(ItemDefinition item, int x, int y, VisualElement parent)
    {
        TradeItemVisual visual = new TradeItemVisual(item, IsValidPlacment, OnPlace, OnPickup);
        if (root.style.visibility == Visibility.Hidden)
        {
            visual.style.visibility = Visibility.Hidden;
        }
        else
        {
            visual.style.visibility = Visibility.Visible;

        }
        visual.style.position = Position.Absolute;
        visual.style.top = y * 150;
        visual.style.left = x * 150;
        //visual.style.opacity = 1;
        parent.Add(visual);
    }


    public void HideTradeWindow()
    {
        if (isTradeWindowOpen)
        {
            root.style.visibility = Visibility.Hidden;
            OnHideTradeWindow?.Invoke();
            isTradeWindowOpen = false;
            npcOnCloseAction?.Invoke();
            List<VisualElement> elementsToRemove = new List<VisualElement>();
            foreach(VisualElement ele in NPCGrid.Children())
            {
                if(ele is TradeItemVisual)
                {
                    elementsToRemove.Add(ele);
                }
            }
            foreach (VisualElement ele in PlayerGrid.Children())
            {
                if (ele is TradeItemVisual)
                {
                    elementsToRemove.Add(ele);
                }
            }
            foreach(VisualElement ele in elementsToRemove)
            {
                ele.RemoveFromHierarchy();
            }
            if(itemOnCursor != null)
            {
                root.Remove(itemOnCursor);
                itemOnCursor = null;
            }


        }
    }


    // Update is called once per frame
    public void DoUpdate()
    {
        if (playerInput.actions["Interact"].triggered && isTradeWindowOpen)
        {
            HideTradeWindow();
        }
    }
}
