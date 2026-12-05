using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class SnowMeltingSystem : MonoBehaviour
{

    [Header("Snow Melting")]
    public GameObject meltedGroundPrefab;
    public float cellSize = 2f;
    public float groundHeight = 0.01f;

    private HashSet<Vector2Int> meltedCells = new HashSet<Vector2Int>();

    private InventorySystem inventorySystem;
    private OxygenSystem oxygenSystem;
    private Transform meltedGroundContainer;
    private WorldEnvironment worldEnvironment;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventorySystem = GetComponent<InventorySystem>();

        worldEnvironment = GetComponent<WorldEnvironment>();
    }

    // Update is called once per frame
    void Update()
    {
        bool isOverworld = SceneManager.GetActiveScene().name == "Overworld";

        if (meltedGroundContainer != null)
        {
            meltedGroundContainer.gameObject.SetActive(isOverworld);
        }

        if (!isOverworld)
        {
            return;
        }

        if (Time.timeScale == 0f)
        {
            return;
        }

        if (inventorySystem.GetItemQuantity(InventoryItemType.HeatTank2) <= 0)
        {
            return;
        }

        if (oxygenSystem == null)
        {
            oxygenSystem = FindAnyObjectByType<OxygenSystem>();
        }

        if (oxygenSystem == null || oxygenSystem.isInBase)
        {
            return;
        }

        Vector2Int cell = GetCellCoordinates(oxygenSystem.transform.position);

        MeltCell(cell);
    }

    private Vector2Int GetCellCoordinates(Vector3 position)
    {
        int x = Mathf.FloorToInt(position.x / cellSize);
        int z = Mathf.FloorToInt(position.z / cellSize);

        return new Vector2Int(x, z);
    }

    private void MeltCell(Vector2Int cell, bool generateOxygen = true)
    {
        if (!meltedCells.Add(cell))
        {
            return;
        }

        if (meltedGroundContainer == null)
        {
            GameObject container = new GameObject("MeltedGround");

            container.transform.SetParent(transform);
            meltedGroundContainer = container.transform;
        }

        Vector3 position = new Vector3((cell.x + 0.5f) * cellSize, groundHeight, (cell.y + 0.5f) * cellSize);

        Instantiate(meltedGroundPrefab, position, meltedGroundPrefab.transform.rotation, meltedGroundContainer);

        if (generateOxygen)
        {
            worldEnvironment.IncreaseAtmosphericOxygen();
        }

        Debug.Log("Melted cells: " + meltedCells.Count + " | Atmospheric Oxygen: " + worldEnvironment.atmosphericOxygen.ToString("F2") + "%");
    }

    public void ResetMeltedGround()
    {
        meltedCells.Clear();

        if (meltedGroundContainer != null)
        {
            Destroy(meltedGroundContainer.gameObject);
            meltedGroundContainer = null;
        }
    }

    public List<Vector2Int> GetMeltedCells()
    {
        return new List<Vector2Int>(meltedCells);
    }

    public void RestoreMeltedCells(List<Vector2Int> cells)
    {
        ResetMeltedGround();

        if (cells == null)
        {
            return;
        }

        foreach (Vector2Int cell in cells)
        {
            MeltCell(cell, false);
        }
    }
}
