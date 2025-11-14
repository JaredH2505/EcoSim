using System;
using UnityEngine;

//Based On https://gamedev-resources.com/code-the-grid-based-inventory-system-grid-series-part-2/

//Add option to right click menu to create nrw copty of this class
[CreateAssetMenu(fileName = "New Item", menuName = "Data/Item")]

//Basic item scritable object
[Serializable]
public class ItemDefinition : ScriptableObject
{
    public string ID = Guid.NewGuid().ToString();
    public string FriendlyName;
    public string Description;
    public int SellPrice;
    public Sprite Icon;
    public Dimensions SlotDimension;
}

//Basic data struct, requires tag to be viewable in the Unity inspector menu
[Serializable]
public struct Dimensions
{
    public int Height;
    public int Width;
}
