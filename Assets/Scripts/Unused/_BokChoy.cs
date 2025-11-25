using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class _BokChoy : MonoBehaviour
{
    [Header("General")]
    public float growthSpeed = 1.0f;
    private int currentPhase = 0;
    public enum growthPhases
    {
        Germination = 0,
        Seedling = 1,
        VegetativePhaseOne = 2,
        VegetativePhaseTwo = 3,
        Mature = 4
    }

    [Header("Germination")]
    public GameObject germination;
    private SkinnedMeshRenderer germinationMeshRenderer;
    public Animator germinationAnimator;
    // private string germination_leafWidthBlend = "LeafWidth";
    // private string germination_leafHeigthBlend = "LeafWidth";
    // private string germination_sproutBlend = "Sprout";
    private string germination_stemBlend = "Stem";
    //private string germination_hypocotylBlend = "Hypocotyl"; 

    [Header("Seedling")]
    public GameObject seedling;
    private SkinnedMeshRenderer seedlingMeshRenderer;
    public Animator seedlingAnimator;
    // private string seedling_leafWidthBlend = "LeafWidth";
    // private string seedling_leafHeigthBlend = "LeafWidth";
    // private string seedling_sproutBlend = "Sprout";
    // private string seedling_stemBlend = "Stem";
    // private string seedling_hypocotylBlend = "Hypocotyl"; 

    [Header("VegetativeOne")]
    public GameObject vegetativeOne;
    public Animator vegetativeOneAnimator;

    [Header("VegetativeTwo")]
    public GameObject vegetativeTwo;
    public Animator vegetativeTwoAnimator;

    [Header("Mature")]
    public GameObject mature;
    public Animator matureAnimator;
    public float frequency = 1f;
    public float amplitude = 100f;
    private int blendShapeIndex = -1;

    private bool hasAnimationEnded = false;
    private int lastStateHash = 0;

    void Awake()
    {
        currentPhase = -1;
        changeGrowthPhase();
    }
    
    void Start()
    {
        germinationMeshRenderer = germination.GetComponent<SkinnedMeshRenderer>();
        seedlingMeshRenderer = seedling.GetComponent<SkinnedMeshRenderer>();

        if (germinationMeshRenderer.sharedMesh == null)
        {
            Debug.LogError("SkinnedMeshRenderer's sharedMesh is null!");
            return;
        }

        blendShapeIndex = germinationMeshRenderer.sharedMesh.GetBlendShapeIndex(germination_stemBlend);
        if (blendShapeIndex < 0)
        {
            blendShapeIndex = germinationMeshRenderer.sharedMesh.GetBlendShapeIndex("blendShape." + germination_stemBlend);
        }
    }

    public GameObject GetPhaseObject(int phase)
    {
        switch (phase)
        {
            case (int)growthPhases.Germination: return germination;
            case (int)growthPhases.Seedling: return seedling;
            case (int)growthPhases.VegetativePhaseOne: return vegetativeOne;
            case (int)growthPhases.VegetativePhaseTwo: return vegetativeTwo;
            case (int)growthPhases.Mature: return mature;
            default: return null;
        }
    }

    void changeGrowthPhase()
    {
        if (currentPhase == Enum.GetValues(typeof(growthPhases)).Length - 1) 
            currentPhase = 0;
        else
            currentPhase++;

        for (int i = 0; i < System.Enum.GetNames(typeof(growthPhases)).Length; i++)
        {
            if (i != currentPhase)
            {
                GetPhaseObject(i).SetActive(false);
            }
            else 
            {
                GetPhaseObject(i).SetActive(true);
            }
        }
    }

    void calculatePlantGrowthSpeed(Animator animator)
    {
        animator.speed = growthSpeed;
    }

    void calculateLeafProperty(){}

    Animator GetCurrentPhaseAnimator()
    {
        switch ((growthPhases)currentPhase)
        {
            case growthPhases.Germination: return germinationAnimator;
            case growthPhases.Seedling: return seedlingAnimator;
            case growthPhases.VegetativePhaseOne: return vegetativeOneAnimator;
            case growthPhases.VegetativePhaseTwo: return vegetativeTwoAnimator;
            case growthPhases.Mature: return matureAnimator;
            default: return null;
        }
    }

    void LateUpdate()
    {
        Animator currentAnimator = GetCurrentPhaseAnimator();
        if (currentAnimator == null) return;

        calculatePlantGrowthSpeed(currentAnimator);

        AnimatorStateInfo stateInfo = currentAnimator.GetCurrentAnimatorStateInfo(0);
        int currentStateHash = stateInfo.fullPathHash;

        if (currentStateHash != lastStateHash)
        {
            hasAnimationEnded = false;
            lastStateHash = currentStateHash;
        }

        float progress = stateInfo.normalizedTime;

        if (!stateInfo.loop && progress >= 1.0f && !hasAnimationEnded)
        {
            hasAnimationEnded = true;
            changeGrowthPhase();
        }

        if ((growthPhases)currentPhase == growthPhases.Germination &&
            germinationMeshRenderer != null && blendShapeIndex >= 0)
        {
            float weight = (Mathf.Sin(Time.time * frequency * Mathf.PI * 2f) * 0.5f + 0.5f) * amplitude;
            germinationMeshRenderer.SetBlendShapeWeight(blendShapeIndex, weight);
        }
    }
}