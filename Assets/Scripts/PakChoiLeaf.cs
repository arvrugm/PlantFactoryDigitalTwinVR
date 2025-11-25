using UnityEngine;
using System;
using System.Collections.Generic;

public class PakChoiLeaf : PakChoiPart
{
    // public override DateTime sproutedTime { get; set; }
    public override int growthTime { get; set; }
    public override bool isGrowing { get; set; } = true;
    public override float firstTimeProgress { get; set; }
    // private bool isLeafOpen = false;
    // public float currentSpeed = 0f;
    // public float speedChangeRate = 2f;
    public SkinnedMeshRenderer leafSMR;
    public Animator anim;
    // private Tween moveTween;
    public float angleRad;
    // public float heightPercentage;
    // public float originalHeight;
    public float radius;
    // float delayTime = 0f;
    public float rotation_offset_leaf;
    // public Color colour = new Color(0f, 0f, 0f, 0.1f);
    // float lastRadius = float.NegativeInfinity; 
    public float plantTargetGrowthPercentage = 1.0f;
    [SerializeField] private List<GameObject> leafParts;

    [Serializable]
    public class JointData
    {
        public ConfigurableJoint joint;
        public Vector3 originalAnchor;
        public Vector3 originalConnectedAnchor;
        public Vector3 originalAxis;
        public Vector3 originalSecondaryAxis;

        public JointData(ConfigurableJoint j)
        {
            joint = j;
            originalAnchor = j.anchor;
            originalConnectedAnchor = j.connectedAnchor;
            originalAxis = j.axis;
            originalSecondaryAxis = j.secondaryAxis;
        }
    }

    [SerializeField] private List<ConfigurableJoint> leafJoints;
    private List<JointData> jointDatas = new();

    [SerializeField] private Rigidbody petioleRigidbody;
    public ConfigurableJoint joint;
    public GameObject LeafBone;

    public override void Initialize(PakChoi pakChoiMain, int growthTime, float firstTimeProgress)
    {
        // this.originalHeight = this.transform.position.y;
        // targetScale *= scaleFactor;
        this.growthTime = growthTime;
        // sproutedTime = DateTime.Now;
        this.firstTimeProgress = firstTimeProgress;

        // transform.localScale = Vector3.one;
        this.parentScript = pakChoiMain;
        foreach (var k in leafParts)
        {
            leafJoints.Add(k.GetComponent<ConfigurableJoint>());
        }
        foreach (var j in leafJoints)
        {
            j.enablePreprocessing = false;
            j.connectedBody = null;
        }

        // apply tiny scale
        transform.localScale = Vector3.one * 0.001f;

        //reset blend shapes
        for (int i = 0; i < leafSMR.sharedMesh.blendShapeCount; i++)
        {
            leafSMR.SetBlendShapeWeight(i, 0);
        }

        // parentScript = transform.parent?.GetComponent<PakChoi>();
        anim = GetComponent<Animator>();

        jointDatas.Clear();
        foreach (var j in leafJoints)
        {
            j.connectedBody = petioleRigidbody;

            j.xMotion = ConfigurableJointMotion.Locked;
            j.yMotion = ConfigurableJointMotion.Locked;
            j.zMotion = ConfigurableJointMotion.Locked;

            j.angularXMotion = ConfigurableJointMotion.Limited;
            j.angularYMotion = ConfigurableJointMotion.Limited;
            j.angularZMotion = ConfigurableJointMotion.Limited;

            SoftJointLimit limit = new SoftJointLimit
            {
                limit = 8f,
                bounciness = 0f,
                contactDistance = 0f
            };

            j.lowAngularXLimit = limit;
            j.highAngularXLimit = limit;
            j.angularYLimit = limit;
            j.angularZLimit = limit;

            SoftJointLimitSpring spring = new SoftJointLimitSpring
            {
                spring = 1000f,
                damper = 50f
            };

            j.angularXLimitSpring = spring;
            j.angularYZLimitSpring = spring;

            //stronger drives
            JointDrive drive = new JointDrive
            {
                positionSpring = 1000f,
                positionDamper = 50f,
                maximumForce = 500f
            };

            j.angularXDrive = drive;
            j.angularYZDrive = drive;

            j.rotationDriveMode = RotationDriveMode.XYAndZ;
        }

        foreach (var part in leafParts)
        {
            var rb = part.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.mass = 0.1f;
                rb.drag = 5f;
                rb.angularDrag = 10f;
                rb.interpolation = RigidbodyInterpolation.Interpolate;
                rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            }
        }

        Physics.defaultSolverIterations = 8;
        Physics.defaultSolverVelocityIterations = 2;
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
                // OnLeafOpenComplete();
            }

            RebuildJointAfterScale();
        }
        else
            gameObject.transform.localScale = targetScale;
    }


    void RebuildJointAfterScale()
    {
        float scaleFactor = transform.localScale.x;

        foreach (var data in jointDatas)
        {
            ConfigurableJoint j = data.joint;

            j.anchor = data.originalAnchor * scaleFactor;
            j.connectedAnchor = data.originalConnectedAnchor * scaleFactor;

            j.axis = data.originalAxis;
            j.secondaryAxis = data.originalSecondaryAxis;
        }
    }

    void UpdatePosition(float progress)
    {
        if (parentScript == null) return;
        // radius = parentScript.GetRadiusOfClosestPoint(transform.position);
        // if (parentScript.crownGrowing)
        var pos = new Vector3(parentScript.transform.position.x + Mathf.Cos(angleRad) * scaleFactor * progress * 0.36f, parentScript.top.y - 0.88f * parentScript.height * progress, parentScript.transform.position.z + Mathf.Sin(angleRad) * scaleFactor * progress * 0.36f);
        transform.position = pos;
    }

    public override void tick(float progress)
    {
        if (firstTimeProgress == 1.0f) return;
        progress = Mathf.Clamp01((progress - firstTimeProgress) * 1.2f / 1.0f);

        //phases
        float completedPercentage = 0.6f;
        float LeafOpenPercentage = completedPercentage * 0.16f;

        UpdatePosition(progress);
        UpdateScale(completedPercentage, progress);

        if (progress <= 1.0f && progress >= completedPercentage)
        {

            double ScaleProgress = Mathf.Clamp01((progress - completedPercentage) / (1f - completedPercentage));

            leafSMR.SetBlendShapeWeight(0, (float)Math.Clamp(ScaleProgress / 2.50f, 0.0, plantTargetGrowthPercentage) * 100f);
            leafSMR.SetBlendShapeWeight(1, (float)Math.Clamp(ScaleProgress, 0.0, plantTargetGrowthPercentage) * 100f);
            leafSMR.SetBlendShapeWeight(2, (float)Math.Clamp(ScaleProgress, 0.0, plantTargetGrowthPercentage) * 100f);

            anim.SetLayerWeight(5, plantTargetGrowthPercentage);
            anim.speed = 0f;
            anim.Play("CollidersScale", 5, (float)ScaleProgress);
        }
        else if (progress >= completedPercentage)
        {
            leafSMR.SetBlendShapeWeight(0, plantTargetGrowthPercentage * 100f / 2.5f);
            leafSMR.SetBlendShapeWeight(1, plantTargetGrowthPercentage * 100f);
            leafSMR.SetBlendShapeWeight(2, plantTargetGrowthPercentage * 100f);

            anim.SetLayerWeight(5, plantTargetGrowthPercentage);
            anim.speed = 0f;
            anim.Play("CollidersScale", 5, 1.0f);
        }
        // else if (!isLeafOpen)
        if (progress <= LeafOpenPercentage)
        {
            float LeafOpenProgress = 100f - (Mathf.Clamp01(progress / LeafOpenPercentage) * 100f);
            leafSMR.SetBlendShapeWeight(3, LeafOpenProgress);
        }
        else
            leafSMR.SetBlendShapeWeight(3, 0f);
    }

    public void UpdateColour(Color colour)
    {
        var propertyBlock = new MaterialPropertyBlock();
        
        propertyBlock.SetColor("_TintColour", colour);
        leafSMR.SetPropertyBlock(propertyBlock);
    }

    void OnDestroy()
    {
        CancelInvoke();
    }
}
