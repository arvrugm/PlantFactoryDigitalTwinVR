using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fan : MonoBehaviour
{
    public Transform FanBladesTransform;
    private float rotationSpeed = 1000f;
    private int frameCounter = 0;

    void Update()
    {
        if (frameCounter % 3 == 0)
        {
            FanBladesTransform.Rotate(new Vector3(0, 1, 0), rotationSpeed * Time.deltaTime);
        }
        
        frameCounter++;
    }
}
