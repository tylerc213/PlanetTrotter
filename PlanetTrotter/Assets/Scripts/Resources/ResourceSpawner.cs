using System.Collections.Generic;
using UnityEngine;

public class ResourceSpawner : MonoBehaviour
{

    // Take in resource prefabs
    [Header("Resource Prefabs")]
    public GameObject resource1Prefab;
    public GameObject resource2Prefab;
    public GameObject icePrefab;
    public GameObject resource3Prefab;

    // Take in resource counts to randomly generate at a new game
    [Header("Resource Counts")]
    public int resource1Count = 15;
    public int resource2Count = 10;
    public int iceCount = 20;

    // Find min and max radii for the resources to spawn at
    [Header("Resource Spawn Distance")]
    public float resource1MinRadius = 10f;
    public float resource1MaxRadius = 45f;
    public float resource2MinRadius = 50f;
    public float resource2MaxRadius = 90f;

    // Define distance for resources to be from the edge, and how far the edges are
    public float mapHalfSize = 100f;
    public float edgePadding = 3f;

    // Establish parameters to prevent prefabs from instantiating inside the base
    public Vector3 basePosition = new Vector3(15f, 0f, 0f);
    public float baseExclusionHalfWidth = 9f;

    // Establish parameters to prevent prefabs from spawning within each other
    public float minimumResourceDistance = 3f;

    // Define a type of spawned resources and their types
    private class SpawnedResource
    {
        public GameObject resourceObject;
        public ResourceType resourceType;
    }

    // Create a list for saving resources and their positions
    private List<SpawnedResource> spawnedResources = new List<SpawnedResource>();
    private List<Vector3> spawnedPositions = new List<Vector3>();

    // References the location for a resource
    private Transform resourceContainer;

    // Verifies 4 resources have been assigned
    // Clears existing resources, creates a parent position gameobject, and generates resources
    public void GenerateNewResources()
    {
        if (!PrefabsAssigned())
        {
            return;
        }

        ClearResources();
        CreateResourceContainer();

        SpawnRadialResources(resource1Prefab, ResourceType.Resource1, resource1Count, resource1MinRadius, resource1MaxRadius);
        SpawnRadialResources(resource2Prefab, ResourceType.Resource2, resource2Count, resource2MinRadius, resource2MaxRadius);
        SpawnRandomIce();

    }

    // Receive a list of the resource save data (including type and position) for all current resources
    public List<ResourceSaveData> GetRemainingResources()
    {
        List<ResourceSaveData> remainingResources = new List<ResourceSaveData>();

        foreach (SpawnedResource resource in spawnedResources)
        {
            if (resource.resourceObject == null)
            {
                continue;
            }

            ResourceSaveData data = new ResourceSaveData();

            data.resourceType = resource.resourceType;
            data.position = resource.resourceObject.transform.position;

            remainingResources.Add(data);
        }

        return remainingResources;
    }

    // Clear resources and create a parent gameobject before instantiating each existing prefab in a loop
    public void RestoreResources(List<ResourceSaveData> savedResources)
    {
        ClearResources();
        CreateResourceContainer();

        if (savedResources == null)
        {
            return;
        }
        
        foreach (ResourceSaveData data in savedResources)
        {
            GameObject prefab = GetPrefab(data.resourceType);

            if (prefab == null)
            {
                continue;
            }

            SpawnResource(prefab, data.resourceType, data.position);

        }
    }

    // Remove the last added instance of a given resource
    public void RemoveResource(GameObject resourceObject)
    {
        for (int i = spawnedResources.Count - 1; i >= 0; i--)
        {
            if (spawnedResources[i].resourceObject == resourceObject)
            {
                spawnedResources.RemoveAt(i);
                break;
            }
        }

        if (resourceObject != null)
        {
            Destroy(resourceObject);
        }
    }

    // Preserve the coordinates of the ice object and spawn in reosurce-3 once it is mined
    public void RevealResourceThree(GameObject iceObject)
    {
        Vector3 position = iceObject.transform.position;

        position.y = resource3Prefab.transform.localScale.y / 2f;

        RemoveResource(iceObject);

        SpawnResource(resource3Prefab, ResourceType.Resource3, position);
    }

    // Checks whether all 4 prefabs have been assigned properly
    private bool PrefabsAssigned()
    {
        if (resource1Prefab == null || resource2Prefab == null || icePrefab == null || resource3Prefab == null)
        {
            return false;
        }

        return true;
    }

    // Create a new parent gameobject for the spawned resources
    private void CreateResourceContainer()
    {
        GameObject container = new GameObject("GeneratedResources");

        container.transform.SetParent(transform);
        container.transform.localPosition = Vector3.zero;

        resourceContainer = container.transform;

    }

    // External call to ClearResources()
    public void ClearGeneratedResources()
    {
        ClearResources();
    }

    // Destroys the parent container to remove all spawned resources, and then clears the lists
    private void ClearResources()
    {
        if (resourceContainer != null)
        {
            Destroy(resourceContainer.gameObject);
        }

        spawnedResources.Clear();
        spawnedPositions.Clear();
        resourceContainer = null;
    }

    // Randomly generate a certain amount of the given resource type between two distance parameters
    private void SpawnRadialResources(GameObject prefab, ResourceType resourceType, int count, float minRadius, float maxRadius)
    {
        int spawned = 0;
        int attempts = 0;
        int maxAttempts = count * 50;

        // Find a random angle and radius in the circle and spawn the resource if the position is valid
        while (spawned < count && attempts < maxAttempts)
        {
            attempts++;
            float angle = Random.Range(0f, Mathf.PI * 2f);

            float radius = Mathf.Sqrt(Random.Range(minRadius * minRadius, maxRadius * maxRadius));

            // Convert polar coordinates to cartesian
            float x = basePosition.x + Mathf.Cos(angle) * radius;
            float z = basePosition.z + Mathf.Sin(angle) * radius;

            Vector3 position = new Vector3(x, prefab.transform.localScale.y / 2f, z);

            if (!IsValidPosition(position))
            {
                continue;
            }

            SpawnResource(prefab, resourceType, position);
            spawned++;
        }

    }

    // Can spawn anywhere with random coordinates
    private void SpawnRandomIce()
    {
        int spawned = 0;
        int attempts = 0;
        int maxAttempts = iceCount * 50;

        while (spawned < iceCount && attempts < maxAttempts)
        {
            attempts++;

            float x = Random.Range(-mapHalfSize + edgePadding, mapHalfSize - edgePadding);
            float z = Random.Range(-mapHalfSize + edgePadding, mapHalfSize - edgePadding);

            Vector3 position = new Vector3(x, icePrefab.transform.localScale.y / 2f, z);

            if (!IsValidPosition(position))
            {
                continue;
            }

            SpawnResource(icePrefab, ResourceType.Ice, position);
            spawned++;
        }

    }

    // Instantiate the resource and add it to the instantiated list
    private void SpawnResource(GameObject prefab, ResourceType resourceType, Vector3 position)
    {
        GameObject resourceObject = Instantiate(prefab, position, Quaternion.identity, resourceContainer);

        SpawnedResource resource = new SpawnedResource();

        resource.resourceObject = resourceObject;
        resource.resourceType = resourceType;

        spawnedResources.Add(resource);

        spawnedPositions.Add(new Vector3(position.x, 0f, position.z));

    }

    // Converts a provided resource type into a corresponding prefab type
    private GameObject GetPrefab(ResourceType resourceType)
    {
        switch(resourceType)
        {
            case ResourceType.Resource1:
                return resource1Prefab;

            case ResourceType.Resource2:
                return resource2Prefab;

            case ResourceType.Ice:
                return icePrefab;

            case ResourceType.Resource3:
                return resource3Prefab;

            default:
                return null;
        }
    }

    // Reject positions outside of padded map boundaries, outside of the base, and checks the distance from the selected position to every instantiated position
    private bool IsValidPosition(Vector3 position)
    {
        if (position.x < -mapHalfSize + edgePadding || position.x > mapHalfSize - edgePadding || position.z < -mapHalfSize + edgePadding || position.z > mapHalfSize - edgePadding)
        {
            return false;
        }

        if (Mathf.Abs(position.x - basePosition.x) < baseExclusionHalfWidth && Mathf.Abs(position.z - basePosition.z) < baseExclusionHalfWidth)
        {
            return false;
        }

        foreach (Vector3 existingPosition in spawnedPositions)
        {
            float distance = Vector2.Distance(new Vector2(position.x, position.z), new Vector2(existingPosition.x, existingPosition.z));

            if (distance < minimumResourceDistance)
            {
                return false;
            }
        }

        return true;
    }
}
