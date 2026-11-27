using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class Codebox : MonoBehaviour
{
    public GameObject keypadCodeHint;

    [Header("Managers")]
    public ARRaycastManager raycastManager;
    readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
        // When we tap on the codebox with the key object selected, the keypadCodeHint is revealed

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        keypadCodeHint.SetActive(false);
        raycastManager = GameObject.Find("XR Origin").GetComponent<ARRaycastManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
