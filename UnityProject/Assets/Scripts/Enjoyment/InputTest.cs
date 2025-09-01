using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputTest : MonoBehaviour
{
    public InputActionProperty pinchAction;

    void Update()
    {
        float triggerValue = pinchAction.action.ReadValue<float>();
        //Debug.Log(triggerValue);
    }
}
