using System;
using System.Collections.Generic;

[Serializable]
public class InventorySaveData
{
    public List<string> itemNames = new();
    public List<int> quantities = new();
}