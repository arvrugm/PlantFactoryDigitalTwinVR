using System;
using UnityEngine;

public class PakChoiCrown : PakChoiPart
{
    private Mesh mesh;
    private Vector3[] originalVertices;
    private Vector3[] modifiedVertices;
    public float curvedProgress;
    // public override DateTime sproutedTime { get; set; }
    [HideInInspector]
    public override bool isGrowing { get; set; } = true;
    public override int growthTime { set; get; } = 60; //in days
    public override float firstTimeProgress { get; set; }
    // public override float growthDurationSeconds { set; get; }
    public SkinnedMeshRenderer crownSMR;

    //event flags
    public override void Initialize(PakChoi pakChoiMain, int growthTime, float firstTimeProgress)
    {
        this.growthTime = growthTime;
        // this.sproutedTime = DateTime.Now;
        this.parentScript = pakChoiMain;
        // growthDurationSeconds = this.growthTime * 24f * 60f * 60f;
        // growthDurationSeconds = this.growthTime * 60f;
        mesh = new Mesh();
        this.firstTimeProgress = firstTimeProgress;
        crownSMR.BakeMesh(mesh);
        // Store original vertices
        originalVertices = mesh.vertices;
        modifiedVertices = new Vector3[originalVertices.Length];

        // transform.localScale = Vector3.one * 0.001f;
        scaleFactor *= 4f;
        crownSMR.SetBlendShapeWeight(0, 100f);
    }

    void UpdateScale(float completedPercentage, float progress)
    {
        if (gameObject.transform.localScale.magnitude < targetScale.magnitude)
        {
            // float timeToScale = 60f;
            // float deltaScale = Mathf.Clamp01(GetGrowthProgress(speed) / completedPercentage);
            float deltaScale = Mathf.Clamp01(progress / completedPercentage);
            Vector3 newScale = targetScale * deltaScale;
            gameObject.transform.localScale = Vector3.Min(newScale, Vector3.one);

            if (gameObject.transform.localScale.magnitude >= targetScale.magnitude)
            {
                gameObject.transform.localScale = targetScale;
            }
        }
        else
        {
            gameObject.transform.localScale = targetScale;
            isGrowing = false;
            parentScript.crownGrowing = false;
        }
    }

    //SIGNALS
    public override void tick(float progress)
    {
        progress = (progress - firstTimeProgress) / (1.0f - firstTimeProgress);

        //phases
        float completedPercentage = 0.4f;
        // float progress = GetGrowthProgress(speed);
        curvedProgress = growthCurve.Evaluate(progress);
        UpdateScale(completedPercentage, progress);
    }
}
