using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlendMeshTwo : MonoBehaviour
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
    
    private Mesh meshA;
    private Mesh meshB;
    private Mesh blendedMesh;
    private MeshFilter meshFilter;
    private Vector3[] verticesB;
    private float animationTime = 0f;
    
    void Start()
    {
        Debug.Log("BlendMesh script started");
        meshA = objectA.GetComponent<MeshFilter>().sharedMesh;
        meshB = objectB.GetComponent<MeshFilter>().sharedMesh;
        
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
        
        for (int i = 0; i < meshA.vertices.Length; i++)
        {
            Vector3 vertexA = meshA.vertices[i];
            Vector3 vertexB = FindNearestVertex(vertexA, verticesB);
            
            newVertices[i] = Vector3.Lerp(vertexA, vertexB, blendAmount);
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