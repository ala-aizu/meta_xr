using UnityEngine;
using System.Collections.Generic;
using Meta.XR.MRUtilityKit;

public class MeshManager : MonoBehaviour
{
    public DestructibleGlobalMeshSpawner meshSpawner;
    public List<GameObject> segments = new List<GameObject>();

    void Start()
    {
        Log("MeshManager Start");
        meshSpawner = GetComponent<DestructibleGlobalMeshSpawner>();
        if (meshSpawner == null)
        {
            Err("DestructibleGlobalMeshSpawner component not found!");
            return;
        }
        
        meshSpawner.OnDestructibleMeshCreated.AddListener(SetupMeshComponents);
    }

    public void SetupMeshComponents(DestructibleMeshComponent component)
    {
        Log("Setting up mesh components...");
        
        
        component.GetDestructibleMeshSegments(segments);

        foreach (var obj in segments)
        {
            obj.AddComponent<MeshCollider>();
        }
        Log("Added colliders to " + segments.Count + " segments.");
    }
 
    private void Log(string message)
    {
        Debug.Log("[MeshManager] " + message);
    }
    private void Err(string message)
    {
        Debug.LogError("[MeshManager] " + message);
    }
}
