using System;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;
using System.Collections;

public class Showcase : MonoBehaviour
{
    public GameObject pakChoiPrefab;
    bool isPlanting = false;
    public DateTime currentPlantedTime;
    private GameObject pakChoiInstance;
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
            GameObject obj = Instantiate(pakChoiPrefab, gameObject.transform.position, gameObject.transform.rotation);
            obj.GetComponent<PakChoi>().Initialize(IOTData.Instance.PlantedTime);
            obj.transform.parent = gameObject.transform;
            pakChoiInstance = obj;
        }
        else if (!IOTData.Instance.Planting && isPlanting)
        {
            isPlanting = false;
            Destroy(pakChoiInstance);
            pakChoiInstance = null;
        }
        else if (isPlanting && currentPlantedTime != IOTData.Instance.PlantedTime)
        {
            Destroy(pakChoiInstance);
            pakChoiInstance = null;
            currentPlantedTime = IOTData.Instance.PlantedTime;
            GameObject obj = Instantiate(pakChoiPrefab, gameObject.transform.position, gameObject.transform.rotation);
            obj.GetComponent<PakChoi>().Initialize(IOTData.Instance.PlantedTime);
            obj.transform.parent = gameObject.transform;
            pakChoiInstance = obj;
        }
        pakChoiInstance?.GetComponent<PakChoi>().tick();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            StartCoroutine(postReset());
        }
        if (Input.GetKeyDown(KeyCode.P))
        {
            StartCoroutine(postPlant());
        }
    }

    IEnumerator postReset()
    {
        String resetEndpoint = IOTPipeline.apiURL + "/reset";
        UnityWebRequest req = UnityWebRequest.PostWwwForm(resetEndpoint, "");
        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.Log($"Failed to fetch data: {req.error}.");
        }
        else
        {
            Debug.Log($"Reset successful.");
        }
    }

    IEnumerator postPlant()
    {
        String plantEndpoint = IOTPipeline.apiURL + "/add-bokchoy";
        UnityWebRequest req = UnityWebRequest.PostWwwForm(plantEndpoint, "");
        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.Log($"Failed to fetch data: {req.error}.");
        }
        else
        {
            Debug.Log($"Plant successful.");
        }
    }
}
