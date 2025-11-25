using System.Collections;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;
using UnityEngine.Networking;
using System;

public class IOTPipeline : MonoBehaviour
{
    public GameObject PakChoiPrefab;
    //saving
    // public float tickRate = 60 * 60f; //in seconds
    [System.Serializable]
    public class Part
    {
        //local space
        public Vector3 position;
        public Vector3 rotation;
        public Vector3 scale;
        public string sproutedTime;
    }

    [System.Serializable]
    public class Plant
    {
        //world space
        public Vector3 position;
        public Vector3 rotation;
        public Vector3 scale;
        public List<Part> parts = new List<Part>();
    }

    [System.Serializable]
    public class ListOfPlants : IEnumerable<Plant>
    {
        public List<Plant> plants = new List<Plant>();

        public int Count => plants.Count;
        public Plant this[int index] => plants[index];

        public void Add(Plant plant) => plants.Add(plant);
        public void Remove(Plant plant) => plants.Remove(plant);
        public void RemoveAt(int index) => plants.RemoveAt(index);
        public void Clear() => plants.Clear();
        public bool Contains(Plant plant) => plants.Contains(plant);

        public IEnumerator<Plant> GetEnumerator()
        {
            return plants.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    [SerializeField] private ListOfPlants list = new ListOfPlants();

    [ContextMenu("Save Data")]
    public void saveData()
    {
        string partList = JsonUtility.ToJson(list, true);
        File.WriteAllText(Application.persistentDataPath + "/ListOfPlants.json", partList);
        Debug.Log($"Data saved to {Application.persistentDataPath}/ListOfPlants.json");
    }

    [ContextMenu("Load Data")]
    public void loadData()
    {
        string path = Application.persistentDataPath + "/ListOfPlants.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            list = JsonUtility.FromJson<ListOfPlants>(json);
        }
        else
            Debug.LogWarning($"No file found at {path}");
    }

    //IP of server
    public static string apiURL = "http://103.126.116.206:5000";
    private string dataEndpoint = apiURL + "/data"; 
    float totalPAR = 0f;

    IEnumerator fetchData()
    {
        UnityWebRequest req = UnityWebRequest.Get(dataEndpoint);
        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.Log($"Failed to fetch data: {req.error}");
        }
        else
        {
            string json = req.downloadHandler.text;
            IoTData data = JsonConvert.DeserializeObject<IoTData>(json);
            IOTData.Instance.UpdateData(data);
            int daily_hour = 1;
            totalPAR += data.LightLux * 0.0185f * 0.0036f * daily_hour;
        }
    }

    public class IoTData
    {
        [JsonProperty("Planting")]
        public bool Planting { get; set; }
        [JsonProperty("PlantedTime")]
        public DateTime? PlantedTime { get; set; }
        [JsonProperty("CreatedAt")]
        public string CreatedAt { get; set; }
        [JsonProperty("Temperature")]
        public float Temperature { get; set; }
        [JsonProperty("LightLux")]
        public float LightLux { get; set; }
        [JsonProperty("HumidtyRh")]
        public float HumidityLevel { get; set; }
        [JsonProperty("AirPressure")]
        public float AirPressure { get; set; }
        [JsonProperty("Vpd")]
        public float Vpd { get; set; }
        // [JsonProperty("DewPoint")]
        // public float DewPoint { get; set; }
        [JsonProperty("Co2")]
        public int Co2Level { get; set; }
        public override string ToString()
        {
            return $"[{CreatedAt}] {Temperature.ToString()}, {Co2Level.ToString()}";
        }
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Debug.Log("Running");

            GameObject obj = Instantiate(PakChoiPrefab, new Vector3(-0.852f, 0f, -0.191f), new Quaternion(0f, 0f, 0f, 0f));
        }
    }

    IEnumerator fetchDataFromServer()
    {
        while (true)
        {
            yield return StartCoroutine(fetchData());
            yield return new WaitForSeconds(1f);
        }
    }

    void Start()
    {
        // InvokeRepeating(nameof(tickSystem), tickRate, tickRate);
        StartCoroutine(fetchDataFromServer());
    }
    
    
}

