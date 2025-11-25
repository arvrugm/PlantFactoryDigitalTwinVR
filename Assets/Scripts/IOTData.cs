using System;
using Unity.VisualScripting;
using UnityEngine;

public class IOTData : MonoBehaviour
{
    [Header("Pak Choi")]
    public float pakChoigrowthSpeedMultiplier = 1f;
    public static IOTData Instance { get; private set; }

    [SerializeField] private IOTPipeline.IoTData currentData;
    public event System.Action<IOTPipeline.IoTData> OnDataUpdated;
    public bool Planting => currentData?.Planting ?? false;
    public DateTime PlantedTime { get; set; }

    public float Temperature => currentData?.Temperature ?? 0f;
    public float LightLux => currentData?.LightLux ?? 0f;
    public float HumidityLevel => currentData?.HumidityLevel ?? 0f;
    public float AirPressure => currentData?.AirPressure ?? 0f;
    public float Vpd => currentData?.Vpd ?? 0f;
    public int Co2Level => currentData?.Co2Level ?? 0;
    public string CreatedAt => currentData?.CreatedAt ?? string.Empty;

    public IOTPipeline.IoTData CurrentData => currentData;
    private void Awake()
    {
        PlantedTime = currentData?.PlantedTime ?? DateTime.MinValue;

        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }

    }
    public void UpdateData(IOTPipeline.IoTData newData)
    {
        currentData = newData;
        PlantedTime = currentData?.PlantedTime ?? DateTime.MinValue;
        OnDataUpdated?.Invoke(newData);
        VRCanvas.Instance?.tick();
    }
    public bool IsDataValid()
    {
        return currentData != null && !string.IsNullOrEmpty(currentData.CreatedAt);
    }
    public bool IsTemperatureOptimal()
    {
        if (!IsDataValid()) return false;
        return Temperature >= 15 && Temperature <= 25;
    }

    public bool IsVpdOptimal()
    {
        if (!IsDataValid()) return false;
        return Vpd >= 0.8f && Vpd <= 1.2f;
    }

    public bool IsCo2Optimal()
    {
        if (!IsDataValid()) return false;
        return Co2Level >= 800 && Co2Level <= 1200;
    }

    public bool IsLightLuxOptimal()
    {
        if (!IsDataValid()) return false;
        return LightLux >= 50f && LightLux <= 500f;
    }
}