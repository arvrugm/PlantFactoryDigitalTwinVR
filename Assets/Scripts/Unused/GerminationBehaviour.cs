using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GerminationBehaviour : MonoBehaviour
{
    [Header("Assign the SkinnedMeshRenderer with the BlendShape")]
    public SkinnedMeshRenderer skinnedMeshRenderer;
    [Tooltip("Name of the blend shape to animate")]
    public string blendShapeName = "Stem";
    public float frequency = 1f;
    public float amplitude = 100f;
    private int blendShapeIndex = -1;

    void Start()
    {
        if (skinnedMeshRenderer == null)
        {
            Debug.LogError("SkinnedMeshRenderer not found! Please assign it in the inspector.");
            return;
        }

        if (skinnedMeshRenderer.sharedMesh == null)
        {
            Debug.LogError("SkinnedMeshRenderer's sharedMesh is null!");
            return;
        }

        Debug.Log("Available blend shapes:");
        for (int i = 0; i < skinnedMeshRenderer.sharedMesh.blendShapeCount; i++)
        {
            string name = skinnedMeshRenderer.sharedMesh.GetBlendShapeName(i);
            Debug.Log($"Index {i}: {name}");
        }

        blendShapeIndex = skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex(blendShapeName);
        if (blendShapeIndex < 0)
        {
            blendShapeIndex = skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("blendShape." + blendShapeName);
            
            if (blendShapeIndex < 0)
            {
                Debug.LogError($"BlendShape '{blendShapeName}' not found! Check the console for available blend shapes.");
                return;
            }
        }
        
        Debug.Log($"Found blend shape '{blendShapeName}' at index {blendShapeIndex}");
    }

    void LateUpdate()
    {
        if (skinnedMeshRenderer != null && blendShapeIndex >= 0)
        {
            float weight = (Mathf.Sin(Time.time * frequency * Mathf.PI * 2f) * 0.5f + 0.5f) * amplitude;
            skinnedMeshRenderer.SetBlendShapeWeight(blendShapeIndex, weight);
        }
    }
}
