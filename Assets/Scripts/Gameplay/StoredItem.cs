using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//Based On https://gamedev-resources.com/code-the-grid-based-inventory-system-grid-series-part-2/
//Basic contaiter class for player inventory, needs tag for Unity inspector intergration
[Serializable]
public class StoredItem
{
    public ItemDefinition Details;
    public ItemVisual RootVisual;
}
