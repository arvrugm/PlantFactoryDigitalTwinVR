using System;
using UnityEngine;

public class PakChoiSimple : MonoBehaviour
{
    public float growthDays = 30f;
    public AnimationCurve growthCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    public SkinnedMeshRenderer plantMeshRenderer;
    public string plantID = "SimplePlant001";

    private DateTime plantedTime;
    private float growthDurationSeconds;
    private bool isGrowthComplete = false;

    void Start()
    {
        growthDurationSeconds = growthDays * 24f * 60f * 60f;

        if (!plantMeshRenderer)
            plantMeshRenderer = GetComponent<SkinnedMeshRenderer>();

        LoadOrPlant();
        UpdateGrowth();
    }

    void Update()
    {
        if (!isGrowthComplete)
            UpdateGrowth();
    }

    void UpdateGrowth()
    {
        float progress = GetGrowthProgress();
        ApplyBlendShapes(progress);

        if (progress >= 1f)
            isGrowthComplete = true;
    }

    void ApplyBlendShapes(float progress)
    {
        if (plantMeshRenderer == null || plantMeshRenderer.sharedMesh == null)
            return;

        for (int i = 0; i < plantMeshRenderer.sharedMesh.blendShapeCount; i++)
        {
            plantMeshRenderer.SetBlendShapeWeight(i, progress * 100f);
        }
    }

    float GetGrowthProgress()
    {
        TimeSpan elapsed = DateTime.Now - plantedTime;
        return Mathf.Clamp01((float)elapsed.TotalSeconds / growthDurationSeconds);
    }

    void LoadOrPlant()
    {
        string saved = PlayerPrefs.GetString($"{plantID}_PlantedTime", "");
        if (!string.IsNullOrEmpty(saved) && DateTime.TryParse(saved, out plantedTime))
        {
            // Debug.Log($"Loaded plant time: {plantedTime}");
        }
        else
        {
            plantedTime = DateTime.Now;
            PlayerPrefs.SetString($"{plantID}_PlantedTime", plantedTime.ToString());
            PlayerPrefs.Save();
            // Debug.Log("Planted new seed.");
        }
    }

    [ContextMenu("Reset Plant")]
    public void ResetPlant()
    {
        PlayerPrefs.DeleteKey($"{plantID}_PlantedTime");
        plantedTime = DateTime.Now;
        isGrowthComplete = false;
        PlayerPrefs.SetString($"{plantID}_PlantedTime", plantedTime.ToString());
        PlayerPrefs.Save();
        UpdateGrowth();
    }
}
