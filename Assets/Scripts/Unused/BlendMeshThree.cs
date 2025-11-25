using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlendMeshThree : MonoBehaviour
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
    private Vector3 basePosition; // Store the base (bottom center) position
    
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
        
        // Calculate and store the base position (bottom center)
        Bounds boundsA = CalculateModelBounds(meshA.vertices, originalScaleA);
        basePosition = new Vector3(boundsA.center.x, boundsA.min.y, boundsA.center.z);
        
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
        // Calculate bounds for both models
        Bounds boundsA = CalculateModelBounds(meshA.vertices, originalScaleA);
        Bounds boundsB = CalculateModelBounds(meshB.vertices, originalScaleB);
        
        // Get the minimum Y values (bottom of each model)
        float bottomA = boundsA.min.y;
        float bottomB = boundsB.min.y;
        
        // Get the heights of each model
        float heightA = boundsA.size.y;
        float heightB = boundsB.size.y;
        
        // Get the width and depth ratios
        float widthRatio = boundsB.size.x / boundsA.size.x;
        float depthRatio = boundsB.size.z / boundsA.size.z;
        float heightRatio = heightB / heightA;
        
        // Create new vertices array
        Vector3[] newVertices = new Vector3[meshA.vertices.Length];
        
        // Get bottom center positions for each model (with X and Z from model A for stability)
        Vector3 bottomCenterA = new Vector3(boundsA.center.x, bottomA, boundsA.center.z);
        Vector3 bottomCenterB = new Vector3(boundsA.center.x, bottomB, boundsA.center.z); // Keep X and Z from A
        
        // Interpolate between the bottom centers for current blend (should only affect Y)
        Vector3 currentBottomCenter = Vector3.Lerp(bottomCenterA, bottomCenterB, blendAmount);
        
        for (int i = 0; i < meshA.vertices.Length; i++)
        {
            Vector3 vertexA = meshA.vertices[i];
            Vector3 vertexB = FindNearestVertex(vertexA, verticesB);
            
            if (preserveOriginalScale && growFromBottom)
            {
                // Calculate the vertex height from the bottom of model A
                float vertexHeightFromBottomA = vertexA.y - bottomA;
                
                // Calculate scaled height based on blend and height ratio
                float scaledHeight = vertexHeightFromBottomA * Mathf.Lerp(1.0f, heightRatio, blendAmount);
                
                // Create the new vertex position
                // - X and Z are scaled from the center of model A
                // - Y grows from the bottom
                Vector3 newVertex = new Vector3();
                
                // Calculate the horizontal offset from center
                float xOffsetFromCenter = vertexA.x - boundsA.center.x;
                float zOffsetFromCenter = vertexA.z - boundsA.center.z;
                
                // Scale the horizontal offset based on the blend amount
                float scaledXOffset = xOffsetFromCenter * Mathf.Lerp(1.0f, widthRatio, blendAmount);
                float scaledZOffset = zOffsetFromCenter * Mathf.Lerp(1.0f, depthRatio, blendAmount);
                
                // Compute the new position
                newVertex.x = boundsA.center.x + scaledXOffset;
                newVertex.z = boundsA.center.z + scaledZOffset;
                newVertex.y = currentBottomCenter.y + scaledHeight; // Bottom + scaled height
                
                // Blend between the computed vertex and the target vertex
                newVertices[i] = Vector3.Lerp(newVertex, vertexB, blendAmount * 0.5f);
            }
            else
            {
                // Original behavior
                newVertices[i] = Vector3.Lerp(vertexA, vertexB, blendAmount);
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