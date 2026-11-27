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
        RaycastDragging();
    }

    void RaycastDragging()
    {
        if (Pointer.current == null || !Pointer.current.press.wasPressedThisFrame) return;

        Vector2 screenPosition = Pointer.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            //Update the position of whatever we hit to where ever we are touching. ScreenToWorldPoint?

            if (hit.collider.gameObject.layer == 3)
            {
                GameObject draggable = hit.collider.gameObject;
                draggable.transform.position = hit.transform.position;
            }
        }
    }

    private void SwipeInputHandler()
        {
            float swipeTimer = new float{};
            Vector2 startPos = new Vector2();
            Vector2 endPos;
            Vector2 swipeDirection;

            // Up vector = (0, 1)
            // Down vector = (0, -1)
            // Left vector = (-1, 0)
            // Right vector = (1, 0)
            
            if (swipeTimer > 0)
            {
                swipeTimer -= Time.deltaTime;
            }

            if (Pointer.current.press.wasPressedThisFrame)
            {
                startPos = Pointer.current.position.ReadValue();
                swipeTimer = 1;
                //Debug.Log(startPos);
            }
            else if (Pointer.current.press.wasReleasedThisFrame)
            {
                endPos = Pointer.current.position.ReadValue();

                if (swipeTimer > 0.5 && swipeTimer < 0.9)
                {
                    swipeDirection = (endPos - startPos).normalized;
                    Debug.Log(swipeDirection);
                }
                
            }
            else
            {
                swipeDirection = new Vector2(0, 0);
            }
        }
}
