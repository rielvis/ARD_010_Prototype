using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// Part 2: aim with a target, wait until it is steady, then anchor the model to the real world.
public class StablePlacement : MonoBehaviour
{
    [Header("AR components on the XR Origin")]
    public ARRaycastManager raycastManager;
    public ARPlaneManager planeManager;
    public ARAnchorManager anchorManager;

    [Header("Objects in the scene")]
    public Transform model;
    public Renderer placementTarget;
    public TMP_Text statusText;

    [Header("Placement rules")]
    [Tooltip("The smallest surface, in metres, that the model can be placed on.")]
    public float minimumSurfaceSize = 0.5f;
    [Tooltip("How far, in metres, the phone must be above the surface. 0.8 m means floors only.")]
    public float minimumCameraHeight = 0.8f;
    [Tooltip("How far, in metres, the target may wobble and still count as steady.")]
    public float steadyDistance = 0.035f;
    [Tooltip("How long, in seconds, the target must stay steady.")]
    public float steadyTime = 1.5f;

    [Header("Target colours")]
    public Color waitingColour = new Color(1f, 0.7f, 0.1f);
    public Color readyColour = new Color(0.2f, 0.9f, 0.4f);

    [Header("Planes")]
    [Tooltip("Hide the detected planes while the model is placed, so you see it cleanly in the room.")]
    public bool hidePlanesWhenPlaced = true;

    readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
    Transform cameraTransform;

    // Where the target is now, and whether it has been steady for long enough.
    Pose targetPose;
    ARPlane steadyPlane;
    Vector3 steadyPoint;
    float steadyTimer;
    bool readyToPlace;

    // The anchor that holds the model once it has been placed.
    ARAnchor anchor;
    bool placing;

    void Start()
    {
        cameraTransform = Camera.main.transform;
        model.gameObject.SetActive(false);
        placementTarget.gameObject.SetActive(false);
    }

    void Update()
    {
        bool tapped = Pointer.current != null && Pointer.current.press.wasPressedThisFrame;

        if (anchor == null)
        {
            // The model has not been placed yet
            FindSteadyTarget();
            if (tapped && readyToPlace && !placing) PlaceModel();
        }
        else
        {
            CheckTracking();
            if (hidePlanesWhenPlaced) SetPlanesVisible(false);

            if (tapped) PickUpModel();
        }
    }

    void FindSteadyTarget()
    {
        readyToPlace = false;

        if (ARSession.state != ARSessionState.SessionTracking)
        {
            HideTarget("Starting AR. Move your phone slowly from side to side.");
            return;
        }

        // Fire a ray from the centre of the screen.
        Vector2 screenCentre = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        if (!raycastManager.Raycast(screenCentre, hits, TrackableType.PlaneWithinPolygon))
        {
            HideTarget("Point your phone at the floor and move it slowly to scan");
            return;
        }

        ARRaycastHit hit = hits[0];
        ARPlane plane = planeManager.GetPlane(hit.trackableId);
        Vector3 point = hit.pose.position;

        // Only accept a large, level floor that is still being tracked.
        bool goodSurface = plane != null
            && plane.alignment == PlaneAlignment.HorizontalUp
            && plane.trackingState == TrackingState.Tracking
            && plane.size.x >= minimumSurfaceSize
            && plane.size.y >= minimumSurfaceSize
            && cameraTransform.position.y - point.y >= minimumCameraHeight;
        
        if (!goodSurface)
        {
            HideTarget("Keep scanning. Aim at a larger area of clear floor.");
            return;
        }

        // Turn the model to face the phone, but keep it upright.
        Vector3 towardsCamera = cameraTransform.position - point;
        towardsCamera.y = 0f;
        Quaternion rotation = towardsCamera.sqrMagnitude > 0.0001f
            ? Quaternion.LookRotation(towardsCamera)
            : Quaternion.identity;
        targetPose = new Pose(point, rotation);

        // Has the target stayed close to where it started?
        if (plane != steadyPlane || Vector3.Distance(point, steadyPoint) > steadyDistance)
        {
            steadyPlane = plane;
            steadyPoint = point;
            steadyTimer = 0f;
        }
        else
        {
            // Ignore long pauses, for example when the app was in the background
            steadyTimer += Mathf.Min(Time.deltaTime, 0.1f);
        }

        readyToPlace = steadyTimer >= steadyTime;

        placementTarget.transform.SetPositionAndRotation(targetPose.position, targetPose.rotation);
        placementTarget.material.color = readyToPlace ? readyColour : waitingColour;
        placementTarget.gameObject.SetActive(true);
        SetStatus(readyToPlace ? "Ready. Tap the screen to place the plant." : "Hold your phone steady...");
    }

    async void PlaceModel()
    {
        placing = true;
        SetStatus("Placing...");

        /// Ask AR Foundation to create an anchor: a point that the phone keeps
        /// matched to the real world, even as its understanding of the room improves.
        var result = await anchorManager.TryAddAnchorAsync(targetPose);
        placing = false;

        if (!result.status.IsSuccess())
        {
            ResetSteady();
            SetStatus("That did not work. Scan the floor again and retry.");
            return;
        }

        anchor = result.value;

        // Make the model a child of the anchor, sitting exactly on it.
        model.SetParent(anchor.transform, false);
        model.localPosition = Vector3.zero;
        model.localRotation = Quaternion.identity;
        model.gameObject.SetActive(true);
        placementTarget.gameObject.SetActive(false);
    }

    void CheckTracking()
    {
        bool tracking = ARSession.state == ARSessionState.SessionTracking && anchor.trackingState == TrackingState.Tracking;

        // Hide the model rather than show it in the wrong place.
        model.gameObject.SetActive(tracking);
        SetStatus(tracking 
            ? "Walk slowly around the model. Tap to pick it up again." 
            : "Tracking lost. Point your phone back at the model and move slowly.");
    }

    void PickUpModel()
    {
        // Take the model off the anchor before removing the anchor
        model.SetParent(null);
        model.gameObject.SetActive(false);
        anchorManager.TryRemoveAnchor(anchor);
        anchor = null;
        ResetSteady();
        SetPlanesVisible(true);
    }

    void SetPlanesVisible(bool visible)
    {
        /// Each detected plane is a GameObject. Hiding it removes the yellow shape,
        /// but AR Foundation keeps tracking the plane, so raycasts still work.
        foreach (ARPlane plane in planeManager.trackables)
        {
            if (plane.gameObject.activeSelf != visible) plane.gameObject.SetActive(visible);
        }
    }

    void HideTarget(string message)
    {
        ResetSteady();
        placementTarget.gameObject.SetActive(false);
        SetStatus(message);
    }

    void ResetSteady()
    {
        steadyPlane = null;
        steadyTimer = 0f;
        readyToPlace = false;
    }

    void SetStatus(string message)
    {
        if (statusText != null)
        {
            statusText.text = message;
        }
    }
}