using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PlacementManager : MonoBehaviour
{
    [Header("AR Managers on XR Origin")]
    public ARRaycastManager raycastManager;
    public ARPlaneManager planeManager;
    public ARAnchorManager anchorManager;

    [Header("Puzzle Root")]
    public Transform puzzleRoot;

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

        Vector2 screenPosition = Pointer.current.position.ReadValue();

        // Fire a ray from the sccreen into the "real world". Did it hit a detected surface?
        if (raycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose; // hits[0] is the closest surface
            puzzleRoot.SetPositionAndRotation(hitPose.position, hitPose.rotation);
            puzzleRoot.gameObject.SetActive(true);
        }
    }
}
