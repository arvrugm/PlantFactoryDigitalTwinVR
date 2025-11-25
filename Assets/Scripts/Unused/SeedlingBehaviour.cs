using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SeedlingBehaviour : MonoBehaviour
{
    public SkinnedMeshRenderer smr;
    public int blendShapeIndex = 2;
    public float amplitude = 100f;
    public float frequency = 1f; 
    void Update()
    {
        if (smr != null)
        {
            float time = Time.time;
            float weight = (Mathf.Sin(time * frequency * 2 * Mathf.PI) + 1f) / 2f * amplitude;
            smr.SetBlendShapeWeight(blendShapeIndex, weight);
        }
    }
}
