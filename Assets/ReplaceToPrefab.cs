using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class ReplaceWallsWithPrefab : MonoBehaviour
{
    public GameObject wallPrefab; // Drag your WallPrefab here

    [ContextMenu("Replace All Children With Prefab")]
    void ReplaceAllChildrenWithPrefab()
    {
#if UNITY_EDITOR
        if (wallPrefab == null)
        {
            Debug.LogError("No prefab assigned.");
            return;
        }

        // Copy children to a list first
        var children = new System.Collections.Generic.List<Transform>();
        foreach (Transform child in transform)
        {
            children.Add(child);
        }

        foreach (Transform child in children)
        {
            // Save current transform and name
            Vector3 pos = child.position;
            Quaternion rot = child.rotation;
            Vector3 scale = child.localScale;
            string name = child.name;

            // Create new prefab instance as a child of this GameObject
            GameObject newWall = (GameObject)PrefabUtility.InstantiatePrefab(wallPrefab, transform);
            newWall.transform.position = pos;
            newWall.transform.rotation = rot;
            newWall.transform.localScale = scale;
            newWall.name = name; // Optional: preserves your existing names

            // Destroy original
            DestroyImmediate(child.gameObject);
        }

        Debug.Log("All child walls replaced with prefab!");
#endif
    }
}
