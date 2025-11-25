using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class VRController : MonoBehaviour
{
    [Header("Animations")]
    public InputActionProperty leftPinchAnimationAction;
    public InputActionProperty leftGripAnimationAction;
    public InputActionProperty rightGripAnimationAction;
    public InputActionProperty rightPinchAnimationAction;
    public Animator leftHandAnimator, rightHandAnimator;
    [Header("Menu")]
    public Transform leftHandTransformation;
    public GameObject gaze;

    void Update()
    {
        float leftTriggerValue = leftPinchAnimationAction.action.ReadValue<float>();
        leftHandAnimator.SetFloat("Trigger", leftTriggerValue);

        float leftGripValue = leftGripAnimationAction.action.ReadValue<float>();
        leftHandAnimator.SetFloat("Grip", leftGripValue);

        float rightTriggerValue = rightGripAnimationAction.action.ReadValue<float>();
        rightHandAnimator.SetFloat("Trigger", rightTriggerValue);

        float rightGripValue = rightPinchAnimationAction.action.ReadValue<float>();
        rightHandAnimator.SetFloat("Grip", rightGripValue);


        float z = leftHandTransformation.eulerAngles.z;

        // check if hand is upside down, disable menu 
        if (z > 180f) 
            z -= 360f;

        if (z > 0f)
        {
            gaze.SetActive(true);
        }
        else
        {
            gaze.SetActive(false);
        }
    }
}
