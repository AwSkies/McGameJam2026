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

    public GameObject itemsContaineObject;
    private Transform itemsContainerTransform;

    [Header("Tuning")]
    // ADDED: Controls probability of spawning (0.0 = never, 1.0 = always)
    [Range(0f, 1f)]
    public float spawnChance = 0.3f; 

    [Range(0.1f, 2.0f)] 
    public float spawnScale = 0.75f;

    public bool randomizePerShelf = true;
    public bool randomRotationY = true;

    // X axis = Distance (0 to 6), Y axis = Probability Weight
    public AnimationCurve distanceWeightCurve; 
    public Vector3 shelfOffset;

    private Vector2Int gridSize = new Vector2Int(4, 4);

    void Start()
    {
        if (itemsContaineObject != null)
        {
            itemsContainerTransform = itemsContaineObject.transform;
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
                // ADDED: The 30% Chance Check
                // Random.value returns a float between 0.0 and 1.0
                if (Random.value > spawnChance) 
                {
                    continue; // Skip this shelf, spawn nothing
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

                instance.transform.localScale = prefabToSpawn.transform.localScale * spawnScale;
            }
        }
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
    
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        for (int x = 0; x < gridSize.x; x++)
        {
            for (int y = 0; y < gridSize.y; y++)
            {
                Vector3 center = GridToWorld(new Vector2Int(x, y));
                Gizmos.DrawWireCube(center, new Vector3(cellSize, 1, cellSize));
            }
        }
    }
}