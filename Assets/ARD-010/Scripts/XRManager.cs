using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class XRManager : MonoBehaviour
{
    [Header("AR Managers on XR Origin")]
    public ARPlaneManager planeManager;
    public ARAnchorManager anchorManager;
    public ARRaycastManager raycastManager;
    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    [Header("Game Manager")]
    public GameManager gameManager;

    [Header("Puzzle Root")]
    private bool puzzleIsPlaced;
    private float scaleInRate;
    public GameObject puzzleRootInstance;
    public GameObject puzzleRootPrefab;

    [Header("Player")]
    public Transform playerTransform;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        switch (gameManager.gameState)
        {
            case GameManager.GameState.Start: Update_GSStart(); break;
            case GameManager.GameState.Setting: Update_GSSetting(); break;
            case GameManager.GameState.Playing: Update_GSPlaying(); break;
            case GameManager.GameState.Pass: Update_GSPass(); break;
            case GameManager.GameState.End: Update_GSEnd(); break;
        }
    }
    private void Update_GSStart()
    {
        planeManager.enabled = false;
        puzzleRootInstance = null;
        puzzleIsPlaced = false;
    }
    private void Update_GSSetting()
    {
        SetARPlaneVisualisation(true);
        planeManager.enabled = true;
        PuzzlePlacement();
        if (puzzleRootInstance != null)
        {
            SetARPlaneVisualisation(false);
            gameManager.SetGSPlaying();
        }
    }
    private void Update_GSPlaying()
    {
        ObjectPickupping();
        if (gameManager.heldItem != null) HoldObject();
    }
    private void Update_GSPass()
    {
        if (gameManager.heldItem != null) HoldObject();
    }
    private void Update_GSEnd()
    {
        
    }

    async void PuzzlePlacement()
    {
        // Pointer means a touchscreen on the phone, or the mouse in the Editor.
        if (Pointer.current == null || !Pointer.current.press.wasPressedThisFrame) return;

        Vector2 screenPosition = Pointer.current.position.ReadValue();

        // Fire a ray from the sccreen into the "real world". Did it hit a detected surface?
        if (raycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            // Get the pose of the first plane we hit and create an anchor at that pose
            Pose hitPose = hits[0].pose;
            var result = await anchorManager.TryAddAnchorAsync(hitPose);
            if (!result.status.IsSuccess()) return;
            ARAnchor anchor = result.value;

            // Get the direction the player is facing
            Vector3 forward = playerTransform.forward;
            forward.y = 0f;
            Quaternion rotation = Quaternion.LookRotation(forward);

            /// Instantiate the puzzle and set it to a variable in the game manager
            /// ...everything above this can be used for any object placement
            puzzleRootInstance = Instantiate(puzzleRootPrefab, anchor.transform.position, rotation, anchor.transform);
        }
    }

    void ObjectPickupping()
    {
        if (Pointer.current == null || !Pointer.current.press.wasPressedThisFrame) return;

        Vector2 screenPosition = Pointer.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.collider.gameObject.tag == "Pickupable")
            {
                // hit.collider.gameObject.transform = in front of the player
                gameManager.heldItem = hit.collider.gameObject;
                gameManager.isHoldingItem = true;
            }
        }
    }

    void HoldObject()
    {
        Vector3 offset = new Vector3(0f, -0.2f, 0.8f);

        if (gameManager.isHoldingItem)
        {
            gameManager.heldItem.transform.SetParent(Camera.main.transform);
            gameManager.heldItem.transform.localPosition = offset;
            gameManager.heldItem.transform.localRotation = Quaternion.identity;
        }
    }

    public void DropObject()
    {
        if (gameManager.heldItem == null || !gameManager.isHoldingItem) return;
        gameManager.heldItem.transform.SetParent(null);
        gameManager.heldItem = null;
        gameManager.isHoldingItem = false;
    }

    private void SetARPlaneVisualisation(bool enable)
    {
        foreach (ARPlane plane in planeManager.trackables)
        {
            plane.GetComponent<ARPlaneMeshVisualizer>().enabled = enable;
            plane.GetComponent<MeshRenderer>().enabled = enable;
            plane.GetComponent<LineRenderer>().enabled = enable;
        }
    }
}
