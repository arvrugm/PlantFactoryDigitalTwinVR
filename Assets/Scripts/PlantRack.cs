using System;
using System.Collections.Generic;
using UnityEngine;

public class PlantRack : MonoBehaviour
{
    public List<Transform> placementList = new List<Transform>();
    public GameObject placements; 
    private List<GameObject> pakChoiList = new List<GameObject>();
    public GameObject pakChoiPrefab;
    public bool isPlanting = false;
    public DateTime currentPlantedTime;

    [Header("Lag Prevention")]
    public bool restrictPlantAmount = true;
    [Range(0f, 1f)]
    public float restrictPercentage = 0.2f; 
    void Awake()
    {
        foreach (Transform transform in placements.GetComponentsInChildren<Transform>())
        {
            if (transform.tag != "Non-Transform")
                placementList.Add(transform);
        }
    }

    void Start()
    {
        InvokeRepeating(nameof(tick), 0f, 1f);
    }

    public void tick()
    {
        if (IOTData.Instance.Planting && !isPlanting)
        {
            isPlanting = true;
            currentPlantedTime = IOTData.Instance.PlantedTime;
            foreach (Transform pos in placementList)
            {
                if (restrictPlantAmount)
                {
                    int randNum = UnityEngine.Random.Range(1, 100);
                    if (randNum <= 100 - (100 * restrictPercentage)) continue; 
                }
                GameObject obj = Instantiate(pakChoiPrefab, pos);
                obj.GetComponent<PakChoi>().Initialize(IOTData.Instance.PlantedTime);
                pakChoiList.Add(obj);
            }
        }
        else if (!IOTData.Instance.Planting && isPlanting)
        {
            isPlanting = false;
            for (int i = pakChoiList.Count - 1; i >= 0; i--)
            {
                Destroy(pakChoiList[i]);
                pakChoiList.RemoveAt(i);
            }
        }
        else if (isPlanting && currentPlantedTime != IOTData.Instance.PlantedTime)
        {
            for (int i = pakChoiList.Count - 1; i >= 0; i--)
            {
                Destroy(pakChoiList[i]);
                pakChoiList.RemoveAt(i);
            }
            currentPlantedTime = IOTData.Instance.PlantedTime;
            foreach (Transform pos in placementList)
            {
                if (restrictPlantAmount)
                {
                    int randNum = UnityEngine.Random.Range(1, 100);
                    if (randNum <= 100 - (100 * restrictPercentage)) continue; 
                }
                GameObject obj = Instantiate(pakChoiPrefab, pos);
                obj.GetComponent<PakChoi>().Initialize(IOTData.Instance.PlantedTime);
                pakChoiList.Add(obj);
            }
        }

        foreach (var pakChoiObject in pakChoiList)
            pakChoiObject.GetComponent<PakChoi>().tick();
    } 
}
