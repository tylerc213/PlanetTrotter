
using System;
using System.Collections.Generic;
using UnityEngine;

public enum ResourceType
{
    Resource1, Resource2, Ice, Resource3
}

[Serializable]
public class ResourceSaveData
{
    public ResourceType resourceType;
    public Vector3 position;
}

[Serializable]
public class InventorySaveData
{
    public int slotIndex;
    public InventoryItemType itemType;
    public int quantity;
}

[Serializable]
public class SaveData
{
    public int version = 1;

    public string sceneName;
    public string savedAt;

    public Vector3 playerPosition;
    public Quaternion playerRotation;

    public float oxygen;
    public bool isInBase;

    public float health;
    public float suitIntegrity;
    public float timeOfDay;
    public float hunger = 100f;

    public List<ResourceSaveData> resources = new List<ResourceSaveData>();

    public List<InventorySaveData> inventory = new List<InventorySaveData>();

    public InventoryItemType equippedItem = InventoryItemType.None;
    public InventoryItemType equippedNutrient = InventoryItemType.None;
    public float nutrientDurability;

    public float temperatureIncrease = 0f;
    public float atmosphericOxygen = 0f;

    public bool snowstormActive = false;
    public float stormTimer = 0f;

    public List<Vector2Int> meltedCells = new List<Vector2Int>();
}

