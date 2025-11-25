using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightCheck : MonoBehaviour
{
    void Start()
    {
        InvokeRepeating(nameof(checkLightLevel), 1f, 1f);
    }

    void Update()
    {

    }

    void checkLightLevel()
    {
        GetComponent<Light>().intensity = IOTData.Instance.LightLux * 0.01f;
    }
}
