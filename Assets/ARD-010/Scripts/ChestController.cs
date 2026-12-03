using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ChestController : MonoBehaviour
{
    /// <summary>
    /// Two main functions: 
    ///     raycast dragging the sliding-tile puzzle, 
    ///     checking the puzzle is in the correct position, 
    ///     and opening the chest when it is correct
    /// </summary>

    [Header("Managers")]
    public ARRaycastManager raycastManager;
    readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        raycastManager = GameObject.Find("XR Origin").GetComponent<ARRaycastManager>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
