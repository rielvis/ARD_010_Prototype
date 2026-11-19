using System.Collections.Generic;
using TMPro;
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
    public Transform puzzleRoot;

    [Header("Player")]
    public Transform playerTransform;

    // The raycast writes its results into this list.
    readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        puzzleRoot.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        // Pointer means a touchscreen on the phone, or the mouse in the Editor.
        if (Pointer.current == null || !Pointer.current.press.wasPressedThisFrame) return;
        
        if (gameManager.gameState == GameManager.GameState.Setting)
        {
            PlacePuzzle();
        }
    }

    void PlacePuzzle()
    {
        Vector2 screenPosition = Pointer.current.position.ReadValue();
        // Fire a ray from the sccreen into the "real world". Did it hit a detected surface?
        if (raycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;
            Vector3 forward = playerTransform.forward;
            forward.y = 0f;

            Quaternion rotation = Quaternion.LookRotation(forward);
            puzzleRoot.SetPositionAndRotation(hitPose.position, rotation);
            puzzleRoot.gameObject.SetActive(true);
        }

        if (puzzleRoot.gameObject.activeInHierarchy)
        {
            gameManager.SetGSPlaying();
        }
    }

    void PickUpObject()
    {
        
    }
}
