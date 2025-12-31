using UnityEngine;
using System.Collections.Generic;
using Meta.XR.MRUtilityKit;

public class MeshManager : MonoBehaviour
{
    public RayGunController raygun;

    private DestructibleGlobalMeshSpawner meshSpawner;
    
    private List<GameObject> segments = new List<GameObject>();

    private DestructibleMeshComponent meshComponent;
    
    void Start()
    {
        Log("MeshManager Start");
        if (raygun == null) Err("raygun not set!");
        raygun.OnHit += DestroyMeshSegment;

        meshSpawner = GetComponent<DestructibleGlobalMeshSpawner>();
        if (meshSpawner == null)
        {
            Err("DestructibleGlobalMeshSpawner component not found!");
        }
        
        meshSpawner.OnDestructibleMeshCreated.AddListener(SetupMeshComponents);
    }

    public void SetupMeshComponents(DestructibleMeshComponent component)
    {
        Log("Setting up mesh components...");
        meshComponent = component;
        
        component.GetDestructibleMeshSegments(segments);

        foreach (var obj in segments)
        {
            obj.AddComponent<MeshCollider>();
        }
        Log("Added colliders to " + segments.Count + " segments.");
    }

    public void DestroyMeshSegment(GameObject segment)
    {
        Log("Attempting to destroy segment: " + segment.name);
        if (segments.Contains(segment) && 
            meshComponent.ReservedSegment != segment)
        {
            meshComponent.DestroySegment(segment);
            Log("Destroyed segment: " + segment.name);
        }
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
