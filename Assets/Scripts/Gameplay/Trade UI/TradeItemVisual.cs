using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class TradeItemVisual : VisualElement
{
    public readonly ItemDefinition item;
    public Vector2 originalPosition;
    private bool isDragging;
    private (bool canPlace, Vector2 position) placementResults;

    private Func<TradeItemVisual, (bool, Vector2)> ShowPlacementTarget;
    private Action<TradeItemVisual, bool> OnPlace;
    private Action<TradeItemVisual> OnPickup;

    private const int sideSize = 150;

    //Called when the the mouse button is let up when mouse is over this item
    //Starts dragging an item or tries to place the item if it is already being moved
    private void OnMouseUpEvent(MouseUpEvent mouseEvent)
    {
        //Start dragging if we not
        if (!isDragging)
        {
            StartDrag();
            OnPickup(this);
            return;
        }
        //End dragging and try to place the new item
        isDragging = false;
        if (placementResults.canPlace)
        {
            SetPosition(new Vector2(
                placementResults.position.x - parent.worldBound.position.x,
                placementResults.position.y - parent.worldBound.position.y));
            OnPlace(this, true);
            return;
        }
        //Can't place the new item at that position so return to original
        SetPosition(new Vector2(originalPosition.x, originalPosition.y));
        OnPlace(this, false);
    }

    public void StopDrag()
    {
        isDragging = false;
        SetPosition(new Vector2(originalPosition.x, originalPosition.y));
        OnPlace(this, false);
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
    public TradeItemVisual(ItemDefinition item, Func<TradeItemVisual, (bool, Vector2)> placementTarget, Action<TradeItemVisual, bool> onPlace, Action<TradeItemVisual> onPickup, bool isHolding = false)
    {
        ShowPlacementTarget = placementTarget;
        OnPlace = onPlace;
        OnPickup = onPickup;
        isDragging = isHolding;
        //Extract information from definition
        this.item = item;
        name = $"{item.FriendlyName}";
        style.height = item.SlotDimension.Height * sideSize;
        style.width = item.SlotDimension.Width * sideSize;
        //Hide item by default
        style.visibility = Visibility.Hidden;
        //Add item icon
        VisualElement icon = new VisualElement
        {
            style = { backgroundImage = item.Icon.texture }
        };
        Label price = new Label
        {
            style = { fontSize = 35, position = Position.Absolute, top = 100, opacity=1 },
            text = $"${EcoSimBridge.GetItemPrice(item)}"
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
        style.visibility = Visibility.Visible;
        RegisterCallback<MouseMoveEvent>(OnMouseMoveEvent);
        RegisterCallback<MouseUpEvent>(OnMouseUpEvent);
    }

    //Destructor that unsubscribes from events
    ~TradeItemVisual()
    {
        UnregisterCallback<MouseMoveEvent>(OnMouseMoveEvent);
        UnregisterCallback<MouseUpEvent>(OnMouseUpEvent);
    }
}
