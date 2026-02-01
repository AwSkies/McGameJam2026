using System.Collections.Generic;
using UnityEngine;

public static class HierarchyUtils
{
    /// <summary>
    /// Returns all children of a parent that have a specific Component attached.
    /// This effectively acts as finding all instances of a specific "Prefab Type".
    /// </summary>
    /// <typeparam name="T">The Component type unique to your Prefab</typeparam>
    /// <param name="root">The parent GameObject to search under</param>
    /// <param name="includeInactive">Should we find disabled children?</param>
    /// <returns>A List of GameObjects containing the component</returns>
    public static List<GameObject> GetChildrenWithComponent<T>(GameObject root, bool includeInactive = true) where T : Component
    {
        List<GameObject> result = new List<GameObject>();

        // GetComponentsInChildren is recursive by default and highly optimized in C++
        T[] components = root.GetComponentsInChildren<T>(includeInactive);

        foreach (T comp in components)
        {
            // We want the GameObject, not the Component itself
            result.Add(comp.gameObject);
        }

        return result;
    }


    public static List<GameObject> FindObjectByNameRecursive(Transform targetRoot, string nameToFind)
    {
        // Start the search from our root
        List<GameObject> result = new List<GameObject>();
        FindRecursive(targetRoot, nameToFind, result);

        return result;
    }

    // --- THE CORE LOGIC ---

    private static void FindRecursive(Transform currentParent, string nameToFind, List<GameObject> list)
    {
        // 1. Check the current parent itself (optional, depending on if you want to find the root)
        if (currentParent.name.Contains(nameToFind))
        {
            list.Add(currentParent.gameObject);
        }

        // 2. Loop through direct children
        foreach (Transform child in currentParent)
        {
            // A. Check if this child is the one
            if (child.name.Contains(nameToFind))
            {
                list.Add(currentParent.gameObject);
            }
            
            // B. If not, RECURSE: Dive deeper into this child's hierarchy
            FindRecursive(child, nameToFind, list);
        }
    }
}