using UnityEngine;
using System;

public class PakChoiCotyledon : PakChoiPart
{
    public float rotation_offset_origin;
    public GameObject cotyledonBone;
    public override int growthTime { get; set; }
    public override float firstTimeProgress { get; set; }
    [HideInInspector]
    public override bool isGrowing { get; set; } = true;
    // public override DateTime sproutedTime { get; set; }

    public float delayTime = 0f;


    public override void Initialize(PakChoi pakChoiMain, int growthTime, float firstTimeProgress)
    {
        this.parentScript = pakChoiMain;
        this.growthTime = growthTime;
        // this.sproutedTime = DateTime.Now;
        this.firstTimeProgress = firstTimeProgress;
        scaleFactor *= 5;
    }
    void Start()
    {
        Quaternion xRotation = Quaternion.Euler(0f, 0f, -85f);
        cotyledonBone.transform.rotation = Quaternion.LookRotation(transform.forward, Vector3.up) * xRotation;
    }

    public void UpdateRotation(float curvedProgress)
    {
        //rotation of stem
        transform.rotation = Quaternion.Euler(0f, rotation_offset_origin + Index * 180f, curvedProgress * -30f);
        //rotation of epicotyl/leaf
        Quaternion xRotation = Quaternion.Euler(0f, 0f, curvedProgress * -85f);
        cotyledonBone.transform.rotation = Quaternion.LookRotation(transform.forward, Vector3.up) * xRotation;
    }

    void UpdateScale(float completedPercentage, float progress)
    {
        if (gameObject.transform.localScale.magnitude < targetScale.magnitude)
        {
            float deltaScale = Mathf.Clamp01(progress / completedPercentage);
            Vector3 newScale = targetScale * deltaScale;
            gameObject.transform.localScale = Vector3.Min(newScale, Vector3.one);

            if (gameObject.transform.localScale.magnitude >= targetScale.magnitude)
            {
                gameObject.transform.localScale = targetScale;
            }
        }
        else
            gameObject.transform.localScale = targetScale;
    }

    public void UpdatePosition()
    {
        var pos = parentScript.transform.position + new Vector3(0, parentScript.height * 0.8f, 0);
        transform.position = pos;

    }

    public override void destroy()
    {
        UnityEngine.Object.Destroy(gameObject);
    }

    public override void tick(float progress)
    {
        progress = (progress - firstTimeProgress) / (1.0f - firstTimeProgress);

        //phases
        float completedPercentage = 0.4f;

        float curvedProgress = growthCurve.Evaluate(progress * 10f);
        UpdatePosition();
        UpdateRotation(curvedProgress);
        UpdateScale(completedPercentage, progress);
    }

    void OnDestroy()
    {
        CancelInvoke();
    }
}