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

                // --- MODIFIED SECTION ---
                // Directly set the local scale to the target vector
                instance.transform.localScale = targetScale;
                // ------------------------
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
}