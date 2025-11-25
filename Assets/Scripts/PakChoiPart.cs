using System;
using UnityEngine;

public abstract class PakChoiPart : MonoBehaviour
{
    public int Index { get; set; }
    public float speed { get; set; }
    // public abstract DateTime sproutedTime { get; set; }
    // public abstract DateTime endTime{ get; set; }
    public abstract int growthTime { get; set; }
    public virtual TimeSpan elapsedTime { get; set; }
    public abstract float firstTimeProgress { get; set; }
    public abstract bool isGrowing { get; set; }
    public PakChoi parentScript { set; get; }
    public float scaleFactor { get; set; }
    public Vector3 targetScale => scaleFactor * Vector3.one;
    public float growthDurationSeconds
    {
        get => growthTime * 60f;
        // growthDurationSeconds = 1f * 24f * 60f * 60f;
    }
    public static AnimationCurve growthCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    public abstract void Initialize(PakChoi pakChoiMain, int growthTime, float firstTimeProgress);
    public virtual void tick(float progress) { }
    public virtual void destroy() { }

    // public float GetGrowthProgress(float speed = 1.0f)
    // {
    //     TimeSpan elapsed = DateTime.Now - sproutedTime;
    //     return Mathf.Clamp01((float)elapsed.TotalSeconds * speed/ growthDurationSeconds);
    // }
}
