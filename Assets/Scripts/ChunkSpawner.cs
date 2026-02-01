using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class ChunkSpawner : MonoBehaviour
{
    [Header("Settings")]
    public float cellSize = 22f;
    public Transform player;

    private List<GameObject> chunkObjects; 
    private GameObject[] loadedPrefabs;
    public string resourceFolderName = "GridItems";
    
    public GameObject chunksContainerObject;
    private Transform chunksContainerTransform;

    // Fixed typo: itemsContaineObject -> itemsContainerObject
    public GameObject itemsContainerObject;
    private Transform itemsContainerTransform;

    [Header("Tuning")]
    // Controls probability of spawning (0.0 = never, 1.0 = always)
    [Range(0f, 1f)]
    public float spawnChance = 0.3f; 
    public Vector3 maxAllowedSize = new Vector3(1.5f, 1.5f, 1.5f);

    // --- MODIFIED SECTION ---
    // Replaced the float scalar with a Vector3 for absolute sizing
    [Tooltip("The absolute X, Y, Z scale applied to every spawned object.")]
    public Vector3 targetScale = Vector3.one; 
    // ------------------------

    public bool randomizePerShelf = true;
    public bool randomRotationY = true;

    // X axis = Distance (0 to 6), Y axis = Probability Weight
    public AnimationCurve distanceWeightCurve; 
    public Vector3 shelfOffset;

    private Vector2Int gridSize = new Vector2Int(4, 4);

    void Start()
    {
        if (itemsContainerObject != null)
        {
            itemsContainerTransform = itemsContainerObject.transform;
        }

        LoadPrefabsFromFolder();
        LoadChunks();
        SpawnEntireGrid();
    }

    void LoadPrefabsFromFolder()
    {
        loadedPrefabs = Resources.LoadAll<GameObject>(resourceFolderName);
        loadedPrefabs = loadedPrefabs.OrderBy(go => go.name).ToArray();

        Debug.Log($"Loaded {loadedPrefabs.Length} prefabs from Resources/{resourceFolderName}");
        
        if (loadedPrefabs.Length == 0)
        {
            Debug.LogError("No prefabs found! Check your Resources folder name.");
        }
    }

    bool LoadChunks()
    {
        if (chunksContainerObject != null)
        {
            chunkObjects = new List<GameObject>();
            chunksContainerTransform = chunksContainerObject.transform;
            foreach (Transform child in chunksContainerTransform)
            {
                chunkObjects.Add(child.gameObject);
            }
        }
        return false;
    }

    void SpawnEntireGrid()
    {
        if (loadedPrefabs == null || loadedPrefabs.Length == 0) return;

        int totalCells = chunkObjects.Count;

        for (int i = 0; i < totalCells; i++)
        {
            Transform chunkTransform = chunkObjects[i].transform;
            
            // Note: Ensure HierarchyUtils is accessible in your project
            List<GameObject> shelfObjects = HierarchyUtils.FindObjectByNameRecursive(chunkTransform, "Shelf");

            GameObject chunkPrefab = GetRandomPrefab();

            foreach (GameObject shelfObject in shelfObjects)
            {
                // The 30% Chance Check
                if (Random.value > spawnChance) 
                {
                    continue; 
                }

                GameObject prefabToSpawn = randomizePerShelf ? GetRandomPrefab() : chunkPrefab;

                Quaternion spawnRotation = shelfObject.transform.rotation;
                if (randomRotationY)
                {
                    spawnRotation *= Quaternion.Euler(0, Random.Range(0f, 360f), 0);
                }

                GameObject instance = Instantiate(
                    prefabToSpawn, 
                    shelfObject.transform.position + shelfOffset, 
                    spawnRotation, 
                    itemsContainerTransform
                );

                FitObjectToBox(instance, maxAllowedSize);
                // ------------------------
            }
        }
    }

    // Measures how big an asset is and clips to a certain size
    void FitObjectToBox(GameObject instance, Vector3 maxDimensions)
    {
        // 1. Reset scale to 1,1,1 so we get the "native" bounds size
        instance.transform.localScale = Vector3.one;

        // 2. Get the total bounds of the object (including all children)
        Bounds bounds = GetTotalBounds(instance);

        // Prevent divide by zero if mesh is missing or zero-sized
        if (bounds.size == Vector3.zero) return;

        // 3. Calculate how much we need to scale down on each axis to fit
        float ratioX = maxDimensions.x / bounds.size.x;
        float ratioY = maxDimensions.y / bounds.size.y;
        float ratioZ = maxDimensions.z / bounds.size.z;

        // 4. Use the smallest ratio to ensure it fits completely within the box 
        // without distorting the aspect ratio (Uniform Scaling).
        float scaleFactor = Mathf.Min(ratioX, ratioY, ratioZ);

        // If you want to allow objects to be SMALLER than the box, 
        // uncomment the line below (prevents scaling UP small objects).
        // if (scaleFactor > 1f) scaleFactor = 1f;

        instance.transform.localScale = Vector3.one * scaleFactor;
    }

    Bounds GetTotalBounds(GameObject obj)
    {
        // Get all renderers in the object and its children
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        
        if (renderers.Length == 0) return new Bounds(obj.transform.position, Vector3.zero);

        // Start with the first renderer's bounds
        Bounds totalBounds = renderers[0].bounds;

        // Encapsulate the rest
        for (int i = 1; i < renderers.Length; i++)
        {
            totalBounds.Encapsulate(renderers[i].bounds);
        }

        return totalBounds;
    }

    GameObject GetRandomPrefab()
    {
        int randomIndex = Random.Range(0, loadedPrefabs.Length);
        return loadedPrefabs[randomIndex];
    }

    // --- EXISTING HELPER METHODS ---

    public Vector2Int WorldToGrid(Vector3 worldPos)
    {
        int x = Mathf.FloorToInt(worldPos.x / cellSize);
        int z = Mathf.FloorToInt(worldPos.z / cellSize);
        x = Mathf.Clamp(x, 1, gridSize.x - 1);
        z = Mathf.Clamp(z, 1, gridSize.y - 1);
        return new Vector2Int(x, z);
    }

    public Vector3 GridToWorld(Vector2Int gridPos)
    {
        float x = (gridPos.x * cellSize) + (cellSize * 0.5f);
        float z = (gridPos.y * cellSize) + (cellSize * 0.5f);
        return new Vector3(x, 0, z);
    }
}