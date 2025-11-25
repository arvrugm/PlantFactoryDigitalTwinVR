using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.UI;

public class VRCanvas : MonoBehaviour
{
    public static VRCanvas Instance { get; private set; }

    public enum menuStates
    {
        Main,
        Information,
        Simulation
    }

    public menuStates currentMenu;

    [Header("Main Menu")]
    public GameObject MainState;

    [Header("Information Menu")]
    public GameObject InformationState;
    public GameObject InformationParent;
    public TextMeshProUGUI notPlantedText;
    public TextMeshProUGUI temperatureText;
    public TextMeshProUGUI lightLuxText;
    public TextMeshProUGUI humidityLevelText;
    public TextMeshProUGUI airPressureText;
    public TextMeshProUGUI vpdText;
    public TextMeshProUGUI co2LevelText;
    public TextMeshProUGUI createdAtText;

    [Header("Simulation Menu")]
    public GameObject SimulationState;
    public TextMeshProUGUI speedMultiplierText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }

        ChangeMenu(menuStates.Main);

        notPlantedText.alpha = 1f;
        InformationParent.GetComponent<CanvasGroup>().alpha = 0f;
    }

    public void tick()
    {
        switch (currentMenu)
        {
            case menuStates.Main:
                break;

            case menuStates.Information:
                if (IOTData.Instance.Planting)
                {
                    temperatureText.text = $"Temperature: {(Mathf.Floor(IOTData.Instance.Temperature * 10) / 10).ToString() + "\u00B0C"}";
                    lightLuxText.text = $"Light Lux: {(Mathf.Floor(IOTData.Instance.LightLux * 10) / 10).ToString()}";
                    humidityLevelText.text = $"Humidity Level: {(Mathf.Floor(IOTData.Instance.HumidityLevel * 10) / 10).ToString()}";
                    airPressureText.text = $"Air Pressure: {(Mathf.Floor(IOTData.Instance.AirPressure * 10) / 10).ToString()}";
                    vpdText.text = $"VPD: {(Mathf.Floor(IOTData.Instance.Vpd * 10) / 10).ToString()}";
                    co2LevelText.text = $"CO2 Level: {(Mathf.Floor(IOTData.Instance.Co2Level * 10) / 10).ToString()}";
                    createdAtText.text = $"Created at {IOTData.Instance.CreatedAt}";
                    notPlantedText.alpha = 0f;
                    InformationParent.GetComponent<CanvasGroup>().alpha = 1f;
                }
                else
                {
                    notPlantedText.alpha = 1f;
                    InformationParent.GetComponent<CanvasGroup>().alpha = 0f;
                }
                break;

            case menuStates.Simulation:
                speedMultiplierText.text = IOTData.Instance.pakChoigrowthSpeedMultiplier.ToString();
                break;
        }

    }

    public void ChangeMenu(menuStates state)
    {
        switch (state)
        {
            case menuStates.Main:
                MainState.SetActive(true);
                InformationState.SetActive(false);
                SimulationState.SetActive(false);
                break;

            case menuStates.Information:
                MainState.SetActive(false);
                InformationState.SetActive(true);
                SimulationState.SetActive(false);
                break;

            case menuStates.Simulation:
                MainState.SetActive(false);
                InformationState.SetActive(false);
                SimulationState.SetActive(true);
                break;
        }

        currentMenu = state;
    }

    public void ToInformation()
    {
        ChangeMenu(menuStates.Information);
    }

    public void ToMain()
    {
        ChangeMenu(menuStates.Main);
    }

    public void ToSimulation()
    {
        ChangeMenu(menuStates.Simulation);
    }

    public void ChangeSpeedMultiplier(float changeAmount)
    {
        if (IOTData.Instance.pakChoigrowthSpeedMultiplier + changeAmount > 0.5f && IOTData.Instance.pakChoigrowthSpeedMultiplier + changeAmount <= 2f)
        IOTData.Instance.pakChoigrowthSpeedMultiplier += changeAmount;
    }

    float changeAmount = 0.25f;
    public void IncreaseSpeedMultiplier()
    {
        ChangeSpeedMultiplier(changeAmount);
    }

    public void DecreaseSpeedMultiplier()
    {
        ChangeSpeedMultiplier(-changeAmount);
    }
}
