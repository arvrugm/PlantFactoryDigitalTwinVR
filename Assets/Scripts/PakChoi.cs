using System.Collections.Generic;
using UnityEngine;
using System;
using JetBrains.Annotations;

[Serializable]
public class LSystemRule
{
    public char predecessor;
    public string successor;
    public float probability = 0.08f;
    
    public LSystemRule(char pred, string succ, float prob = 1.0f)
    {
        predecessor = pred;
        successor = succ;
        probability = prob;
    }
}

public class PakChoi : MonoBehaviour
{
    [Header("L-System Configuration")]
    public string axiom = "S T T";
    public int maxIterations;
    public int currentIteration = 0;

    public float scaleFactor { get; set; } = 0.04f;

    private float baseTemperature = 13.5f;


    [Header("Part Prefabs")]
    public GameObject leafPrefab;
    public GameObject crownPrefab;
    public GameObject cotyledonPrefab;
    public SkinnedMeshRenderer crownSMR = new SkinnedMeshRenderer();


    [Header("Lists")]
    [SerializeField] private List<GameObject> cotyledons = new List<GameObject>();
    [SerializeField] private List<GameObject> leaves = new List<GameObject>();
    GameObject crownObject;
    PakChoiLeaf firstLeaf;
    [SerializeField] private List<int> spawnedLeafIndices = new List<int>();
    [SerializeField] private List<int> spawnedCotyledonIndices = new List<int>();
    private List<LSystemRule> rules = new List<LSystemRule>();

    [Header("States")]
    private bool crownSpawned = false;
    public bool crownGrowing = true;
    float simulatedProgress;
    float leafGrowthSpeed = 1.2f;

    [Header("Crown Geometry")]
    public float firstLeafHeight = 0f;
    public float height = 0f;
    public Vector3 bottom = Vector2.zero;
    public Vector3 top = Vector3.zero;
    private Mesh bakedMesh;
    private float approxRadius = 0f;
    float growthTime = 1f;
    int initialLeafAmount = 4;

    [Header("Pipeline")]
    public bool stop = false;
    public DateTime plantedTime;
    public float daysPassed = 0f;

    //main rotation offset
    private float main_rotation_offset;

    public void Initialize(DateTime plantedTime)
    {
        this.plantedTime = plantedTime;

        offsetTicks = Mathf.FloorToInt((float)(DateTime.Now - plantedTime).TotalSeconds);
        if (offsetTicks > 10) offsetTicks = 0;

        // plantedTime = DateTime.Now;
        bakedMesh = new Mesh();

        main_rotation_offset = UnityEngine.Random.Range(-180f, 180f);


        InitializeRules();
        InterpretAndInstantiate(axiom);
    }

    void InitializeRules()
    {
        //growthDurationSeconds = growthDays * 24f * 60f * 60f;
        rules.Clear();

        //Environmental factor for growth rate
        float envFactor = 1f;
        rules = new()
        {
            new ('S', currentIteration < maxIterations
                    ? $"S L({currentIteration},{envFactor:F2})" : "S",
                Mathf.Clamp01(envFactor)),
            new ('L', "L", 1f),
            new ('T', "T", 1f)
        };
    }
    public void GrowStep()
    {

        currentIteration++;
        axiom = ApplyRules(axiom);
        InterpretAndInstantiate(axiom);
    }

    string ApplyRules(string input)
    {
        string result = "";

        for (int i = 0; i < input.Length; i++)
        {
            char current = input[i];
            bool ruleApplied = false;

            foreach (var rule in rules)
            {
                if (rule.predecessor == current && UnityEngine.Random.value < rule.probability)
                {
                    result += rule.successor;
                    ruleApplied = true;
                    break;
                }
            }

            if (!ruleApplied)
            {
                result += current;
            }
        }
        return result;
    }

    void InterpretAndInstantiate(string axiom, bool reset = false)
    {
        if (reset)
        {
            spawnedLeafIndices.Clear();
            spawnedCotyledonIndices.Clear();
        }

        int leafIndex = 0;
        int cotyledonIndex = 0;


        foreach (char symbol in axiom)
        {
            switch (symbol)
            {
                case 'T':
                    if (!spawnedCotyledonIndices.Contains(cotyledonIndex))
                    {
                        CreateCotyledon(cotyledonIndex);
                        spawnedCotyledonIndices.Add(cotyledonIndex);
                    }
                    cotyledonIndex++;
                    break;
                case 'L':
                    if (!spawnedLeafIndices.Contains(leafIndex))
                    {
                        // if (leafIndex == 0)
                        // {
                            firstLeaf = CreateLeaf(leafIndex);
                            firstLeaf.plantTargetGrowthPercentage = 0.8f;
                        // }
                        // else
                            // CreateLeaf(leafIndex);
                        spawnedLeafIndices.Add(leafIndex);
                    }
                    leafIndex++;
                    break;
                case 'S':
                    if (!crownSpawned)
                    {
                        CreateCrown();
                    }
                    break;
            }
        }
    }

    void CreateCotyledon(int cotyledonIndex)
    {
        if (!cotyledonPrefab) return;
        Vector3 pos = new Vector3(transform.position.x, top.y / 7, transform.position.z);
        // Quaternion rot = Quaternion.Euler(0f, cotyledonIndex * 180f, -30f);
        Quaternion rot = Quaternion.Euler(0f, main_rotation_offset + cotyledonIndex * 180f, 0f);

        Vector3 finalScale = Vector3.one * 0.001f;
        GameObject obj = SpawnPart(cotyledonPrefab, pos, rot, finalScale);
        float offset = UnityEngine.Random.Range(-5f, 5f);
        PakChoiCotyledon cotyledon = obj.GetComponent<PakChoiCotyledon>();
        cotyledon.scaleFactor = scaleFactor;
        cotyledon.Initialize(gameObject.GetComponent<PakChoi>(), (int)growthTime, simulatedProgress);
        cotyledon.Index = cotyledonIndex;
        // Debug.Log($"Offset {rotation_offset}");
        cotyledon.rotation_offset_origin = main_rotation_offset + offset;
        cotyledons.Add(obj);
    }
    PakChoiLeaf CreateLeaf(int leafIndex)
    {
        const float goldenAngleDeg = 137.508f;
        float offset = UnityEngine.Random.Range(-15f, 15f);
        float angleDeg = leafIndex * goldenAngleDeg + main_rotation_offset + offset;

        float angleRad = angleDeg * Mathf.Deg2Rad;
        
        float leafSpacing = 0.004f;


        bakedMesh.Clear();
        crownSMR.BakeMesh(bakedMesh);

        float ypos;

        if (leafIndex == 0)
        {
            ypos = top.y;
            firstLeafHeight = ypos;
            leafIndex = 1;
        }
        else
            ypos = firstLeafHeight + (float)leafIndex * leafSpacing;
        
        Vector3 leafPosition = new Vector3(transform.position.x + Mathf.Cos(angleRad) * (leafIndex * 0.01f), ypos, transform.position.z + Mathf.Sin(angleRad) * (leafIndex * 0.01f));

        Vector3 targetDirection = gameObject.transform.position - leafPosition;

        targetDirection.y = 0f;

        targetDirection.Normalize();

        Quaternion targetRotation = Quaternion.LookRotation(targetDirection, Vector3.up);
        
        Vector3 euler = targetRotation.eulerAngles;
        
        euler.x = -18f;
        Quaternion leafRotation = Quaternion.Euler(euler);

        Vector3 finalScale = Vector3.one * 0.001f;
        GameObject leafObject = SpawnPart(leafPrefab, leafPosition, leafRotation, finalScale);
        // leafObject.transform.position = transform.position;

        PakChoiLeaf leaf = leafObject.GetComponent<PakChoiLeaf>();
        leaf.scaleFactor = scaleFactor;
        if (simulatedProgress == realProgress)
            leaf.Initialize(gameObject.GetComponent<PakChoi>(), (int)growthTime, simulatedProgress);
        else
            leaf.Initialize(gameObject.GetComponent<PakChoi>(), (int)growthTime, PredictProgressWhenLeafSprouts(leafIndex, (float)speed, totalTicksForAllLeaves));
        // leaf.rotation_offset_leaf = main_rotation_offset + offset;
        leaf.angleRad = angleRad;
        leaf.Index = leafIndex;
        leaf.speed = leafGrowthSpeed;
        // leaf.sproutedTime = DateTime.Now;
        // leaf.originalHeight = ypos;
        // leaf.heightPercentage = 1.0f;
        leaves.Add(leafObject);
        return leaf;
    }

    void CreateCrown()
    {
        Vector3 finalScale = Vector3.one * 0.001f;
        crownObject = SpawnPart(crownPrefab, transform.position, transform.rotation, finalScale);
        crownObject.transform.position = transform.position;
        PakChoiCrown crown = crownObject.GetComponent<PakChoiCrown>();
        crown.scaleFactor = scaleFactor;
        crown.Initialize(gameObject.GetComponent<PakChoi>(), (int)growthTime, simulatedProgress);
        crownSpawned = true;

        crownSMR = crownObject.GetComponentInChildren<SkinnedMeshRenderer>();
        calculateBounds();
    }

    GameObject SpawnPart(GameObject prefab, Vector3 pos, Quaternion rot, Vector3 finalScale)
    {
        if (!prefab) return null;
        var go = Instantiate(prefab, pos, rot, transform);
        go.transform.localScale = finalScale;

        return go;
    }

    public float GetRadiusOfClosestPoint(Vector3 point)
    {
        bakedMesh.Clear();
        crownSMR.BakeMesh(bakedMesh);

        Vector3[] vertices = bakedMesh.vertices;
        List<Vector3> worldVertices = new List<Vector3>(vertices.Length);
        foreach (var v in vertices)
            worldVertices.Add(crownSMR.transform.TransformPoint(v));

        Vector3 returnValue = Vector3.zero;
        foreach (Vector3 worldPoint in worldVertices)
        {
            if (Vector3.Distance(worldPoint, point) < Vector3.Distance(returnValue, point) && worldPoint.y > point.y || returnValue == Vector3.zero)
                returnValue = worldPoint;
        }

        Vector3 localPoint = crownSMR.transform.InverseTransformPoint(returnValue);
        float radius = Mathf.Sqrt(Mathf.Pow(localPoint.x, 2) + Mathf.Pow(localPoint.z, 2));
        return radius;
    }


    void calculateBounds()
    {
        if (crownSMR == null) return;

        bakedMesh.Clear();
        crownSMR.BakeMesh(bakedMesh);
        Vector3[] vertices = bakedMesh.vertices;

        Vector3 highest = Vector3.negativeInfinity;
        Vector3 lowest = Vector3.positiveInfinity;
        foreach (var v in vertices)
        {
            Vector3 worldV = v + crownSMR.transform.position;

            if (worldV.y > highest.y)
                highest = worldV;

            if (worldV.y < lowest.y)
                lowest = worldV;
        }
        Vector3 center = crownSMR.bounds.center;
        top = new Vector3(center.x, highest.y, center.z);
        if (bottom == Vector3.zero)
            bottom = new Vector3(center.x, lowest.y, center.z);

        approxRadius = Vector3.Distance(bottom, lowest);

        height = highest.y - lowest.y;
        // Debug.Log($"TOP: {top}");
    }

    void FixSimulatedTick(float realTimeProgress, float speed, int totalTicksForAllLeaves)
    {
        if (totalTicksForAllLeaves > 0)
        {
            simulatedTicks = Mathf.FloorToInt(realTimeProgress * totalTicksForAllLeaves);
        }

        float newDaysPassed = Mathf.FloorToInt((float)(DateTime.Now - IOTData.Instance.PlantedTime).TotalSeconds * speed);

        if (newDaysPassed > 30)
            newDaysPassed = 30;

        float averageDailyGDD = accumulatedGDD / daysPassed;
        if (averageDailyGDD > 0)
            accumulatedGDD += averageDailyGDD * (newDaysPassed - daysPassed);
        else
        {
            float dailyGDD = Mathf.Max(0f, (IOTData.Instance.Temperature - baseTemperature) * speed);
            accumulatedGDD += dailyGDD * (newDaysPassed - daysPassed);
        }

        daysPassed = newDaysPassed;
    }

    int offsetTicks;
    int simulatedTicks = 0;
    int realTick = 0;
    float realProgress = 0f;
    double speed;
    int totalTicksForAllLeaves;
    // int margin = 0;
    public void tick()
    {
        Debug.Log($"Day {GetDaysPassed()}, Temperature {IOTData.Instance.Temperature}");

        float growthDurationSeconds = growthTime * 60f;

        if (IOTData.Instance.IsTemperatureOptimal())
            speed = 1.0f / (10f) * IOTData.Instance.pakChoigrowthSpeedMultiplier;
        else
            speed = 1.0f / (10f) * IOTData.Instance.pakChoigrowthSpeedMultiplier;

        totalTicksForAllLeaves = GetTicksForGrowStep(PredictLeafCount30Days(GetDaysPassed()), (float)speed);

        if (realTick >= totalTicksForAllLeaves && realProgress == simulatedProgress) return;

        daysPassed += (float)speed * 1f;

        if (IOTData.Instance.IsLightLuxOptimal())
            foreach (var leafObj in leaves)
                leafObj.GetComponent<PakChoiLeaf>().UpdateColour(new UnityEngine.Color(0.6521345f, 0.923806f, 0.05016155f, 1f));
        else
            foreach (var leafObj in leaves)
                leafObj.GetComponent<PakChoiLeaf>().UpdateColour(new UnityEngine.Color(0.97f, 0.97f, 0f, 1f));

        //offsetTicks for the delay between transferring plantedTime and starting the script
        realTick = Mathf.FloorToInt((float)(DateTime.Now - plantedTime).TotalSeconds) - offsetTicks;
        simulatedTicks += 1;

        // simulatedProgress = Mathf.Clamp01(simulatedTicks * (float)speed / growthDurationSeconds);

        // //only to round it to the same multiply
        // realProgress = RoundDownToStep(GetGrowthProgress(speed), (float)speed, growthTime);
        Debug.Log($"Delay {simulatedTicks}. {realTick}: {(DateTime.Now - plantedTime).TotalSeconds}");

        // calculate progress based on leaf sprouting timeline
        if (totalTicksForAllLeaves > 0)
        {
            // if (realTick > 10 && realProgress == 0)
            // {
                // realProgress = Mathf.Clamp01(totalTicksForAllLeaves / 30f);
                // Debug.Log($"Proooogress: {realProgress}");
            // }
            // else
            if (realProgress < Mathf.Clamp01((float)realTick / (float)totalTicksForAllLeaves))
                realProgress = Mathf.Clamp01((float)realTick / (float)totalTicksForAllLeaves);
            if (simulatedProgress < Mathf.Clamp01((float)simulatedTicks / (float)totalTicksForAllLeaves))
                simulatedProgress = Mathf.Clamp01((float)simulatedTicks / (float)totalTicksForAllLeaves);
        }

        if (spawnedCotyledonIndices.Count > 0 && simulatedProgress >= 0.3f)
            onCotyledonWither();

        Debug.Log($"PROGRESS: {simulatedProgress}, {realProgress}");
        Debug.Log($"TICK: {simulatedTicks}, {simulatedProgress}, {totalTicksForAllLeaves}");
        crownObject.GetComponent<PakChoiPart>().tick(simulatedProgress);

        if (crownGrowing) calculateBounds();

        foreach (var cotyledonObj in cotyledons)
            cotyledonObj?.GetComponent<PakChoiPart>().tick(simulatedProgress);

        foreach (var leafObj in leaves)
            leafObj?.GetComponent<PakChoiPart>().tick(simulatedProgress);
        GetGDD((float)speed, IOTData.Instance.Temperature);

        if (currentIteration == 0)
        {
            for (int i = 0; i < initialLeafAmount; i++)
            {
                currentIteration++;
                axiom = ApplyRules(axiom);
                InterpretAndInstantiate(axiom);
            }
        }
        // if (simulatedTicks >= GetTicksForGrowStep(currentIteration + 1, (float)speed) && currentIteration < PredictLeafCount30Days(GetDaysPassed()))
        // 19.5 is from 1 / 0.051
        else if (realTick > GetTicksForGrowStep(currentIteration + 1, (float)speed) && currentIteration < PredictLeafCount30Days(GetDaysPassed()))
        {
            Debug.Log($"{simulatedTicks} Leaf {currentIteration}: {PredictProgressWhenLeafSprouts(currentIteration, (float)speed, totalTicksForAllLeaves)}");

            Debug.Log($"{realTick} Real Leaf {currentIteration}: {realProgress}");
            GrowStep();
        }
        Debug.Log($"{simulatedTicks}. Predict {currentIteration + 1}:{GetTicksForGrowStep(currentIteration + 1, (float)speed)}, {currentIteration + 2}:{GetTicksForGrowStep(currentIteration + 2, (float)speed)}, {currentIteration + 3}:{GetTicksForGrowStep(currentIteration + 3, (float)speed)}, {currentIteration + 4}:{GetTicksForGrowStep(currentIteration + 4, (float)speed)}, GDD: {PredictLeafCount30Days(GetDaysPassed())}");

        if (simulatedProgress != realProgress)
        {
            for (int i = currentIteration; i < PredictLeafCount30Days(GetDaysPassed()); i++)
            {
                if (GetTicksForGrowStep(i, (float)speed) < realTick && GetTicksForGrowStep(i, (float)speed) >= simulatedTicks)
                {
                    Debug.Log($"Missed tick(s): {simulatedTicks}, {realTick}, {GetTicksForGrowStep(i, (float)speed)}");
                    currentIteration++;
                    axiom = ApplyRules(axiom);
                    InterpretAndInstantiate(axiom);
                }
            }
            FixSimulatedTick(realProgress, (float)speed, totalTicksForAllLeaves);
        }
    }

    public int GetDaysPassed()
    {
        return Mathf.FloorToInt(daysPassed);
    }

    public int GetTicksForGrowStep(int iteration, float speed)
    {
        float deltaT = Mathf.Max(0f, IOTData.Instance.Temperature - baseTemperature);
        if (deltaT <= 0) return -1;

        float GDD = iteration / 0.051f;
        float timeNeeded = GDD / deltaT;

        //Growing Degree Days (GDD)
        // float timeInTicks = timeNeeded * 24f * 60f * 60f;
        float timeInTicks = timeNeeded; //still in day

        return Mathf.FloorToInt(timeInTicks / speed);
    }
    float accumulatedGDD = 0F;
    public float GetGDD(float speed = 0f, float temperature = 0f)
    {
        if (temperature > 0 && speed != 0f)
        {
            float dailyGDD = Mathf.Max(0f, (temperature - baseTemperature) * speed);
            accumulatedGDD += dailyGDD;
        }
        return accumulatedGDD;
    }

    public float PredictGDD30Days(int predictDayNumber)
    {
        if (predictDayNumber <= 0)
        {
            float currentDailyGDD = Mathf.Max(0f, IOTData.Instance.Temperature - baseTemperature);
            return currentDailyGDD * 30f;
        }
        // if (currentDaysPassed > 30) currentDaysPassed = 30;
        
        // calculate average daily GDD from actual data
        float averageDailyGDD = accumulatedGDD / GetDaysPassed();
        
        // calculate remaining days to reach 30
        float remainingDays = 30f - predictDayNumber;
        float projectedGDD;
        if (remainingDays <= 0)
            projectedGDD = 0;
        else
            projectedGDD = averageDailyGDD * remainingDays;
                
        //project remaining days using average

            return accumulatedGDD + projectedGDD;
    }

    public int PredictLeafCount30Days(int predictDayNumber)
    {
        float predicted30DayGDD = PredictGDD30Days(predictDayNumber);
        
        int predictedLeaves = Mathf.FloorToInt(predicted30DayGDD * 0.051f) + initialLeafAmount;
        
        return predictedLeaves;
    }
    public float PredictProgressWhenLeafSprouts(int leafNumber, float speed, int totalTicks)
    {
        return (float)GetTicksForGrowStep(leafNumber + 1, speed) / ((float)totalTicks - 1);
    }

    public void onCotyledonWither()
    {
        for (int i = spawnedCotyledonIndices.Count - 1; i >= 0; i--)
        {
            int num = spawnedCotyledonIndices[i];
            if (num < cotyledons.Count && cotyledons[num] != null)
            {
                cotyledons[num].GetComponent<PakChoiCotyledon>().destroy();
                spawnedCotyledonIndices.RemoveAt(i);
                cotyledons.RemoveAt(num);

                axiom = axiom.Replace("T", "").Replace(" ", " ").Trim();
            }
        }
    }
}