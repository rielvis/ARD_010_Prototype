using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class InteractionManager : MonoBehaviour
{
    [Header("AR Managers on XR Origin")]
    public ARRaycastManager raycastManager;
    public ARPlaneManager planeManager;
    public ARAnchorManager anchorManager;

    [Header("Game Manager")]
    public GameManager gameManager;

    [Header("Puzzle Root")]
    public GameObject puzzleRootInstance;
    public GameObject puzzleRootPrefab;

    [Header("Player")]
    public Transform playerTransform;
    
    [Header("Held Items")]
    public GameObject heldItem = null;
    public bool isHoldingItem = false;

    [Header("Other")]
    public GameObject chest;

    // The raycast writes its results into this list.
    readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (gameManager.gameState == GameManager.GameState.Setting)
        {
            PlacePuzzle();
        }

        if (gameManager.gameState == GameManager.GameState.Playing)
        {
            PickupObject();
            if (heldItem != null) HoldObject();
        }

    }

    void PlacePuzzle()
    {
        // Pointer means a touchscreen on the phone, or the mouse in the Editor.
        if (Pointer.current == null || !Pointer.current.press.wasPressedThisFrame) return;

        Vector2 screenPosition = Pointer.current.position.ReadValue();

        // Fire a ray from the sccreen into the "real world". Did it hit a detected surface?
        if (raycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;
            Vector3 forward = playerTransform.forward;
            forward.y = 0f;

            Quaternion rotation = Quaternion.LookRotation(forward);

            // puzzleRoot.SetPositionAndRotation(hitPose.position, rotation);
            // puzzleRoot.gameObject.SetActive(true);

            // Instantiate a puzzle root at the hitPose.position and rotation
            Instantiate(puzzleRootPrefab, hitPose.position, rotation);
            GetPuzzle();
        }
    }

    void GetPuzzle()
    {   
        puzzleRootInstance = GameObject.Find("PuzzleRoot(Clone)");
        if (puzzleRootInstance != null) gameManager.SetGSPlaying();
    }

    void PickupObject()
    {
        if (Pointer.current == null || !Pointer.current.press.wasPressedThisFrame) return;

        Vector2 screenPosition = Pointer.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.collider.gameObject.tag == "Pickupable")
            {
                // hit.collider.gameObject.transform = in front of the player
                heldItem = hit.collider.gameObject;
                isHoldingItem = true;
            }
        }
    }

    void HoldObject()
    {
        Vector3 offset = new Vector3(0f, -0.2f, 0.8f);

        if (isHoldingItem)
        {
            heldItem.transform.SetParent(Camera.main.transform);
            heldItem.transform.localPosition = offset;
            heldItem.transform.localRotation = Quaternion.identity;
        }
    }

    public void DropObject()
    {
        if (heldItem == null || !isHoldingItem) return;
        heldItem.transform.SetParent(null);
        heldItem = null;
        isHoldingItem = false;
    }

    // Function to check if the player swipes up and an object is held, then throws if all true
}
