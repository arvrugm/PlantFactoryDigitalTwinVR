using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlendMesh : MonoBehaviour
{
    public GameObject objectA;
    public GameObject objectB;
    
    [Range(0f, 1f)]
    public float blendAmount = 0f;
    
    [Header("Animation Settings")]
    public bool animate = true;
    public float transitionDuration = 3.0f;
    public bool pingPong = true;
    public AnimationCurve transitionCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    
    [Header("Scale Settings")]
    public bool preserveOriginalScale = true;
    public bool growFromBottom = true;
    
    private Mesh meshA;
    private Mesh meshB;
    private Mesh blendedMesh;
    private MeshFilter meshFilter;
    private Vector3[] verticesA;
    private Vector3[] verticesB;
    private Vector3 originalScaleA;
    private Vector3 originalScaleB;
    private float animationTime = 0f;
    
    void Start()
    {
        Debug.Log("BlendMesh script started");
        meshA = objectA.GetComponent<MeshFilter>().sharedMesh;
        meshB = objectB.GetComponent<MeshFilter>().sharedMesh;
        
        // Store original scales
        originalScaleA = objectA.transform.lossyScale;
        originalScaleB = objectB.transform.lossyScale;
        
        // Store the original vertices
        verticesA = meshA.vertices;
        verticesB = meshB.vertices;
        
        meshFilter = GetComponent<MeshFilter>();
        if (meshFilter == null)
            meshFilter = gameObject.AddComponent<MeshFilter>();
            
        if (GetComponent<MeshRenderer>() == null)
            gameObject.AddComponent<MeshRenderer>();
            
        blendedMesh = new Mesh();
        meshFilter.mesh = blendedMesh;
        
        GetComponent<MeshRenderer>().material = objectA.GetComponent<MeshRenderer>().material;
        
        UpdateBlend();
        Debug.Log("BlendMesh script completed");
    }
    
    void Update()
    {
        if (animate)
        {
            animationTime += Time.deltaTime / transitionDuration;
            
            if (pingPong)
            {
                float pingPongValue = Mathf.PingPong(animationTime, 1f);
                
                blendAmount = transitionCurve.Evaluate(pingPongValue);
            }
            else
            {
                float loopedTime = Mathf.Repeat(animationTime, 1f);
                blendAmount = transitionCurve.Evaluate(loopedTime);
            }
        }
        
        UpdateBlend();
    }
    
    void UpdateBlend()
    {
        Vector3[] newVertices = new Vector3[meshA.vertices.Length];
        
        // Calculate bounds to determine relative scale
        Bounds boundsA = CalculateModelBounds(meshA.vertices, originalScaleA);
        Bounds boundsB = CalculateModelBounds(meshB.vertices, originalScaleB);
        
        // Get the lowest point (y-min) for each model
        float bottomA = boundsA.min.y;
        float bottomB = boundsB.min.y;
        
        // Center points (but we'll use the fixed x,z from A for the bottom center)
        Vector3 centerA = boundsA.center;
        
        // Create a fixed bottom center point with x,z from model A, but y from the bottom
        Vector3 bottomCenterA = new Vector3(centerA.x, bottomA, centerA.z);
        
        for (int i = 0; i < meshA.vertices.Length; i++)
        {
            Vector3 vertexA = meshA.vertices[i];
            Vector3 vertexB = FindNearestVertex(vertexA, verticesB);
            
            // First, blend the vertices for shape morphing (standard behavior)
            Vector3 blendedVertex = Vector3.Lerp(vertexA, vertexB, blendAmount);
            
            if (preserveOriginalScale && growFromBottom)
            {
                // Get height ratios between models
                float heightRatioB = boundsB.size.y / boundsA.size.y;
                float widthRatioB = boundsB.size.x / boundsA.size.x;
                float depthRatioB = boundsB.size.z / boundsA.size.z;
                
                // Calculate a scale factor based on the blend amount
                Vector3 currentScale = new Vector3(
                    Mathf.Lerp(1.0f, widthRatioB, blendAmount),
                    Mathf.Lerp(1.0f, heightRatioB, blendAmount),
                    Mathf.Lerp(1.0f, depthRatioB, blendAmount)
                );
                
                // Get the vertical distance from the bottom of model A
                float verticalDistanceFromBottom = vertexA.y - bottomA;
                
                // Get horizontal offset from center of model A
                float xOffset = vertexA.x - centerA.x;
                float zOffset = vertexA.z - centerA.z;
                
                // Apply scale factor to the offset from bottom/center
                float scaledXOffset = xOffset * currentScale.x;
                float scaledZOffset = zOffset * currentScale.z;
                float scaledHeight = verticalDistanceFromBottom * currentScale.y;
                
                // Construct the position with proper scaling from bottom center
                Vector3 scaledVertex = new Vector3(
                    bottomCenterA.x + scaledXOffset,
                    bottomCenterA.y + scaledHeight,
                    bottomCenterA.z + scaledZOffset
                );
                
                // Apply both blending and scaling - we weight these based on blend amount
                // as we progress, we want more influence from the target vertex
                float blendToTargetWeight = blendAmount * 0.7f; // Adjust this value to control blend vs scale
                newVertices[i] = Vector3.Lerp(scaledVertex, blendedVertex, blendToTargetWeight);
            }
            else
            {
                // Just use the standard blended vertex
                newVertices[i] = blendedVertex;
            }
        }
        
        blendedMesh.Clear();
        blendedMesh.vertices = newVertices;
        blendedMesh.triangles = meshA.triangles;
        
        if (meshA.uv.Length > 0)
            blendedMesh.uv = meshA.uv;
        if (meshA.normals.Length > 0)
            blendedMesh.normals = meshA.normals;
        else
            blendedMesh.RecalculateNormals();
            
        blendedMesh.RecalculateBounds();
    }
    
    Bounds CalculateModelBounds(Vector3[] vertices, Vector3 scale)
    {
        if (vertices.Length == 0)
            return new Bounds(Vector3.zero, Vector3.zero);
            
        // Apply the original model's scale to the vertices
        Vector3[] scaledVertices = new Vector3[vertices.Length];
        for (int i = 0; i < vertices.Length; i++)
        {
            scaledVertices[i] = Vector3.Scale(vertices[i], scale);
        }
        
        Bounds bounds = new Bounds(scaledVertices[0], Vector3.zero);
        for (int i = 1; i < scaledVertices.Length; i++)
        {
            bounds.Encapsulate(scaledVertices[i]);
        }
        
        return bounds;
    }
    
    Vector3 FindNearestVertex(Vector3 targetVertex, Vector3[] vertices)
    {
        float minDistanceSqr = Mathf.Infinity;
        Vector3 nearestVertex = Vector3.zero;
        
        foreach (Vector3 vertex in vertices)
        {
            float distSqr = (targetVertex - vertex).sqrMagnitude;
            if (distSqr < minDistanceSqr)
            {
                minDistanceSqr = distSqr;
                nearestVertex = vertex;
            }
        }
        
        return nearestVertex;
    }
    
    public void SetBlendAmount(float amount)
    {
        animate = false;
        blendAmount = Mathf.Clamp01(amount);
    }
    
    public void AnimateToTarget(float targetBlend, float duration)
    {
        StartCoroutine(AnimateBlend(blendAmount, targetBlend, duration));
    }
    
    private IEnumerator AnimateBlend(float startBlend, float endBlend, float duration)
    {
        animate = false;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float normalizedTime = elapsed / duration;
            blendAmount = Mathf.Lerp(startBlend, endBlend, transitionCurve.Evaluate(normalizedTime));
            yield return null;
        }
        
        blendAmount = endBlend;
    }
}