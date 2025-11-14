using System;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEditor.Progress;

//Based on https://gamedev-resources.com/code-the-grid-based-inventory-system-grid-series-part-2/
//Class for Items in the player inventory
public class ItemVisual : VisualElement
{
    private readonly ItemDefinition item;
    public Vector2 originalPosition;
    private bool isDragging;
    private (bool canPlace, Vector2 position) placementResults;

    private Func<ItemVisual,(bool, Vector2)> ShowPlacementTarget;
    private Action<ItemVisual> OnPlace;

    //Called when the the mouse button is let up when mouse is over this item
    //Starts dragging an item or tries to place the item if it is already being moved
    private void OnMouseUpEvent(MouseUpEvent mouseEvent)
    {
        //Start dragging if we not
        if (!isDragging)
        {
            StartDrag();
            PlayerInventory.UpdateItemDetails(item);
            return;
        }
        //End dragging and try to place the new item
        isDragging = false;
        if (placementResults.canPlace)
        {
            SetPosition(new Vector2(
                placementResults.position.x - parent.worldBound.position.x,
                placementResults.position.y - parent.worldBound.position.y));
            OnPlace(this);
            return;
        }
        //Can't place the new item at that position so return to original
        SetPosition(new Vector2(originalPosition.x, originalPosition.y));
    }
    //Start dragging item
    public void StartDrag()
    {
        isDragging = true;
        originalPosition = worldBound.position - parent.worldBound.position;
        BringToFront();
    }
    //Make landing spot highlight if we are dragging else skip
    private void OnMouseMoveEvent(MouseMoveEvent mouseEvent)
    {
        if (!isDragging) { return; }
        SetPosition(GetMousePosition(mouseEvent.mousePosition));
        placementResults = ShowPlacementTarget(this);
        //placementResults = PlayerInventory.Instance.ShowPlacementTarget(this);
    }
    //Convert mouse position in screen space to UI space
    public Vector2 GetMousePosition(Vector2 mousePosition) =>
        new Vector2(mousePosition.x - (layout.width / 2) -
        parent.worldBound.position.x, mousePosition.y - (layout.height / 2) -
        parent.worldBound.position.y);


    //Public constructor that populated based in ItemDefinition ScriptableObject 
    public ItemVisual(ItemDefinition item, Func<ItemVisual, (bool, Vector2)> placementTarget, Action<ItemVisual> onPlace)
    {
        ShowPlacementTarget = placementTarget;
        OnPlace = onPlace;
        //Extract information from definition
        this.item = item;
        name = $"{item.FriendlyName}";
        style.height = item.SlotDimension.Height * PlayerInventory.SlotDimension.Height;
        style.width = item.SlotDimension.Width * PlayerInventory.SlotDimension.Width;
        //Hide item by default
        style.visibility = Visibility.Hidden;
        //Add item icon
        VisualElement icon = new VisualElement
        {
            style = { backgroundImage = item.Icon.texture }
        };
        Label price = new Label
        {
            style = { fontSize = 35, position =  Position.Absolute, top = 100 },
            text = $"${item.SellPrice}" 
        };
        Add(icon);
        Add(price);
        //Add item styling and listener to events
        icon.AddToClassList("visual-icon");
        price.AddToClassList("visual-price");
        AddToClassList("visual-icon-container");
        RegisterCallback<MouseMoveEvent>(OnMouseMoveEvent);
        RegisterCallback<MouseUpEvent>(OnMouseUpEvent);
    }
    //Set items position
    public void SetPosition(Vector2 position)
    {
        style.left = position.x;
        style.top = position.y;
    }
    //Hide item visual, unregister to events
    public void HideItem()
    {
        style.visibility = Visibility.Hidden;
        UnregisterCallback<MouseMoveEvent>(OnMouseMoveEvent);
        UnregisterCallback<MouseUpEvent>(OnMouseUpEvent);
    }
    //Show item viusal, reregister to events
    public void ShowItem()
    {
        style.visibility= Visibility.Visible;
        RegisterCallback<MouseMoveEvent>(OnMouseMoveEvent);
        RegisterCallback<MouseUpEvent>(OnMouseUpEvent);
    }

    //Destructor that unsubscribes from events
    ~ItemVisual()
    {
        UnregisterCallback<MouseMoveEvent>(OnMouseMoveEvent);
        UnregisterCallback<MouseUpEvent>(OnMouseUpEvent);
    }
}
