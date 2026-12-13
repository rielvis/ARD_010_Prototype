using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using Unity.Collections;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using Unity.XR.CoreUtils;
using System;

public class XRManager : MonoBehaviour
{
    [Header("AR Managers on XR Origin")]
    public ARPlaneManager planeManager;
    public ARAnchorManager anchorManager;
    public ARRaycastManager raycastManager;
    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    [Header("Other Managers")]
    public GameManager gameManager;
    public InventoryManager inventoryManager;
    public PuzzleManager puzzleManager;

    [Header("Puzzle Root")]
    private bool puzzleIsPlaced;
    public GameObject floorPlane;
    public GameObject puzzleRootInstance;
    public GameObject puzzleRootPrefab;
    private bool isPlacingPuzzle;
    private Pose previewPose;
    private readonly List<PreviewRendererMaterials> previewMaterials = new List<PreviewRendererMaterials>();

    private sealed class PreviewRendererMaterials
    {
        public Renderer renderer;
        public Material[] originalMaterials;
        public Material[] previewMaterials;
    }

    private Transform[] sides = new Transform[2];

    [Header("Player")]
    public Transform playerTransform;
    private Vector3 previousPlayerPosition;
    private bool hasPreviousPlayerPosition;
    private bool movingBackwardsWhileFacingForward;

    [Header("Other")]
    [SerializeField] private float throwForce;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (playerTransform != null)
        {
            previousPlayerPosition = playerTransform.position;
            hasPreviousPlayerPosition = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        UpdatePlayerMovementDirection();

        if (gameManager.gameState != GameManager.GameState.Playing)
        {
            RestoreHighlightedObject();
        }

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
        RestoreOriginalMaterials();
        if (puzzleRootInstance != null) Destroy(puzzleRootInstance);
        puzzleRootInstance = null;
        puzzleIsPlaced = false;
        isPlacingPuzzle = false;
    }
    private void Update_GSSetting()
    {
        SetARPlaneVisualisation(true);
        planeManager.enabled = true;
        PuzzlePlacement();
        if (puzzleIsPlaced)
        {
            puzzleManager = puzzleRootInstance.GetComponent<PuzzleManager>();
            sides[0] = GameObject.Find("SideA").transform;
            sides[1] = GameObject.Find("SideB").transform;
            gameManager.SetGSPlaying();
        }
    }
    private void Update_GSPlaying()
    {
        SetARPlaneVisualisation(false);
        FindObjectToPickUp();

        if (IsMovingBackwardsWhileFacingForward())
        {
            gameManager.centrePanel.SetActive(true);
            gameManager.centreText.text = "Don't move backwards!";
        }
        else
        {
            gameManager.centrePanel.SetActive(false);
        }
        
        if (inventoryManager.heldItem != null) HoldObject();
    }
    private void Update_GSPass()
    {
        if (inventoryManager.heldItem != null) HoldObject();
    }
    private void Update_GSEnd()
    {
        
    }

    public void TouchObject()
    {
        if (Pointer.current == null || !Pointer.current.press.wasPressedThisFrame) return;

        Vector2 screenPosition = Pointer.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.collider.gameObject.GetComponent<ObjectController>().canBeTouched)
            {
                // flash-highlight the object to show that it was touched
            }
        }
    }

    void HoldObject()
    {
        Vector3 offset = new Vector3(0f, -0.2f, 0.8f);

        if (inventoryManager.isHoldingItem)
        {
            inventoryManager.heldItem.transform.SetParent(Camera.main.transform);
            inventoryManager.heldItem.transform.localPosition = offset;
            inventoryManager.heldItem.transform.localRotation = Quaternion.identity;
        }
    }

    public void ThrowObject()
    {
        if (inventoryManager.heldItem == null || !inventoryManager.isHoldingItem) return;

        if (inventoryManager.heldItem.GetComponent<ObjectController>().side == ObjectController.Sides.A)
        {
            inventoryManager.heldItem.transform.SetParent(sides[0]);
        }
        else if (inventoryManager.heldItem.GetComponent<ObjectController>().side == ObjectController.Sides.B)
        {
            inventoryManager.heldItem.transform.SetParent(sides[1]);
        }

        inventoryManager.heldItem.GetComponent<Collider>().isTrigger = false;
        inventoryManager.heldItem.GetComponent<Rigidbody>().isKinematic = false;
        inventoryManager.heldItem.GetComponent<Rigidbody>().useGravity = true;
        inventoryManager.heldItem.GetComponent<Rigidbody>().linearVelocity = playerTransform.forward * throwForce;
        
        
        inventoryManager.heldItem = null;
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

/// <summary>
/// The code below is mostly AI generated. See AI_Use_Record.md for details on how AI was used.
/// </summary>


    #region Puzzle Placement

    private void PuzzlePlacement()
    {
        if (puzzleIsPlaced || isPlacingPuzzle) return;

        if (puzzleRootInstance == null)
        {
            puzzleRootInstance = Instantiate(puzzleRootPrefab);
            SetPreviewMaterials(puzzleRootInstance);
            puzzleRootInstance.SetActive(false);
        }

        Vector2 screenCentre = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        if (!raycastManager.Raycast(screenCentre, hits, TrackableType.PlaneWithinPolygon))
        {
            puzzleRootInstance.SetActive(false);
            return;
        }

        ARRaycastHit hit = hits[0];
        ARPlane plane = planeManager.GetPlane(hit.trackableId);
        if (plane == null || plane.alignment != PlaneAlignment.HorizontalUp ||
            plane.trackingState != TrackingState.Tracking)
        {
            puzzleRootInstance.SetActive(false);
            return;
        }

        Vector3 forward = playerTransform.forward;
        forward.y = 0f;
        Quaternion rotation = forward.sqrMagnitude > 0.0001f
            ? Quaternion.LookRotation(forward)
            : Quaternion.identity;
        previewPose = new Pose(hit.pose.position, rotation);

        puzzleRootInstance.transform.SetPositionAndRotation(previewPose.position, previewPose.rotation);
        puzzleRootInstance.SetActive(true);

        bool intersectsWall = PuzzleIntersectsTrackedWall();
        UpdatePlacementPrompt(intersectsWall);

        // Pointer means a touchscreen on the phone, or the mouse in the Editor.
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame &&
            !intersectsWall)
        {
            PlacePuzzleOnAnchor();
        }
    }

    private void UpdatePlacementPrompt(bool intersectsWall)
    {
        gameManager.centrePanel.SetActive(true);
        gameManager.centreText.text = intersectsWall
            ? "Puzzle is intersecting with a wall.\n\nLook for another location..."
            : "Scan the room and tap the screen to place the puzzle.\n\nTrace the edges between floors and walls for better tracking.";
    }

    async void PlacePuzzleOnAnchor()
    {
        isPlacingPuzzle = true;
        var result = await anchorManager.TryAddAnchorAsync(previewPose);
        isPlacingPuzzle = false;

        if (!result.status.IsSuccess()) return;

        ARAnchor anchor = result.value;
        puzzleRootInstance.transform.SetParent(anchor.transform, true);
        GameObject floor = Instantiate(floorPlane, anchor.transform);
        floor.transform.localPosition = Vector3.zero;
        RestoreOriginalMaterials();
        puzzleIsPlaced = true;
    }

    #endregion

    #region Wall Intersection

    private bool PuzzleIntersectsTrackedWall()
    {
        Renderer[] renderers = puzzleRootInstance.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0) return false;

        foreach (ARPlane plane in planeManager.trackables)
        {
            if (plane.alignment != PlaneAlignment.Vertical ||
                plane.trackingState != TrackingState.Tracking)
            {
                continue;
            }

            foreach (Renderer renderer in renderers)
            {
                if (BoundsIntersectPlaneBoundary(renderer.bounds, plane))
                {
                    return true;
                } 
            }
        }

        return false;
    }

    private bool BoundsIntersectPlaneBoundary(Bounds bounds, ARPlane plane)
    {
        Vector3 min = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
        Vector3 max = new Vector3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity);

        for (int i = 0; i < 8; i++)
        {
            Vector3 corner = bounds.center + new Vector3(
                (i & 1) == 0 ? -bounds.extents.x : bounds.extents.x,
                (i & 2) == 0 ? -bounds.extents.y : bounds.extents.y,
                (i & 4) == 0 ? -bounds.extents.z : bounds.extents.z);
            Vector3 planeSpaceCorner = plane.transform.InverseTransformPoint(corner);
            min = Vector3.Min(min, planeSpaceCorner);
            max = Vector3.Max(max, planeSpaceCorner);
        }

        const float planeTolerance = 0.02f;
        if (min.y > planeTolerance || max.y < -planeTolerance) return false;

        NativeArray<Vector2> boundary = plane.boundary;

        if (boundary.Length < 3)
        {
            Vector2 centre = plane.centerInPlaneSpace;
            Vector2 extents = plane.extents;
            return RectanglesOverlap(
                min.x, min.z, max.x, max.z,
                centre.x - extents.x, centre.y - extents.y,
                centre.x + extents.x, centre.y + extents.y);
        }

        for (int i = 0; i < boundary.Length; i++)
        {
            Vector2 point = boundary[i];
            if (PointInRectangle(point, min.x, min.z, max.x, max.z)) return true;

            Vector2 nextPoint = boundary[(i + 1) % boundary.Length];
            if (SegmentIntersectsRectangle(point, nextPoint, min.x, min.z, max.x, max.z)) return true;
        }

        return PointInPolygon(new Vector2(min.x, min.z), boundary)
            || PointInPolygon(new Vector2(min.x, max.z), boundary)
            || PointInPolygon(new Vector2(max.x, min.z), boundary)
            || PointInPolygon(new Vector2(max.x, max.z), boundary);
    }

    private static bool PointInRectangle(Vector2 point, float minX, float minY, float maxX, float maxY)
    {
        return point.x >= minX && point.x <= maxX && point.y >= minY && point.y <= maxY;
    }

    private static bool RectanglesOverlap(float minAX, float minAY, float maxAX, float maxAY,
        float minBX, float minBY, float maxBX, float maxBY)
    {
        return minAX <= maxBX && maxAX >= minBX && minAY <= maxBY && maxAY >= minBY;
    }

    private static bool PointInPolygon(Vector2 point, NativeArray<Vector2> polygon)
    {
        bool inside = false;
        for (int i = 0, j = polygon.Length - 1; i < polygon.Length; j = i++)
        {
            Vector2 current = polygon[i];
            Vector2 previous = polygon[j];
            if ((current.y > point.y) != (previous.y > point.y) &&
                point.x < (previous.x - current.x) * (point.y - current.y) /
                (previous.y - current.y) + current.x)
            {
                inside = !inside;
            }
        }

        return inside;
    }

    private static bool SegmentIntersectsRectangle(Vector2 start, Vector2 end,
        float minX, float minY, float maxX, float maxY)
    {
        float tMin = 0f;
        float tMax = 1f;
        Vector2 direction = end - start;

        return ClipSegment(-direction.x, start.x - minX, ref tMin, ref tMax)
            && ClipSegment(direction.x, maxX - start.x, ref tMin, ref tMax)
            && ClipSegment(-direction.y, start.y - minY, ref tMin, ref tMax)
            && ClipSegment(direction.y, maxY - start.y, ref tMin, ref tMax);
    }

    private static bool ClipSegment(float p, float q, ref float tMin, ref float tMax)
    {
        if (Mathf.Abs(p) < 0.000001f) return q >= 0f;

        float ratio = q / p;
        if (p < 0f)
        {
            if (ratio > tMax) return false;
            if (ratio > tMin) tMin = ratio;
        }
        else
        {
            if (ratio < tMin) return false;
            if (ratio < tMax) tMax = ratio;
        }

        return true;
    }

    #endregion

    #region Puzzle Preview Materials

    private void SetPreviewMaterials(GameObject puzzleRoot)
    {
        foreach (Renderer renderer in puzzleRoot.GetComponentsInChildren<Renderer>(true))
        {
            Material[] originalMaterials = renderer.sharedMaterials;
            Material[] previewRendererMaterials = new Material[originalMaterials.Length];

            for (int i = 0; i < originalMaterials.Length; i++)
            {
                if (originalMaterials[i] == null) continue;

                Material previewMaterial = new Material(originalMaterials[i]);
                SetMaterialAlpha(previewMaterial, 0.45f);
                previewRendererMaterials[i] = previewMaterial;
            }

            renderer.sharedMaterials = previewRendererMaterials;
            previewMaterials.Add(new PreviewRendererMaterials
            {
                renderer = renderer,
                originalMaterials = originalMaterials,
                previewMaterials = previewRendererMaterials
            });
        }
    }

    void SetMaterialAlpha(Material material, float alpha)
    {
        if (material.HasProperty("_Surface"))
        {
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            material.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0f);
            material.SetOverrideTag("RenderType", "Transparent");
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)RenderQueue.Transparent;
        }

        SetColorAlpha(material, "_BaseColor", alpha);
        SetColorAlpha(material, "_Color", alpha);
        SetColorAlpha(material, "_FaceColor", alpha);
        SetColorAlpha(material, "_OutlineColor", alpha);
    }

    void SetColorAlpha(Material material, string propertyName, float alpha)
    {
        if (!material.HasProperty(propertyName)) return;

        Color color = material.GetColor(propertyName);
        color.a *= alpha;
        material.SetColor(propertyName, color);
    }

    void RestoreOriginalMaterials()
    {
        foreach (PreviewRendererMaterials materials in previewMaterials)
        {
            if (materials.renderer != null)
            {
                materials.renderer.sharedMaterials = materials.originalMaterials;
            }

            foreach (Material previewMaterial in materials.previewMaterials)
            {
                Destroy(previewMaterial);
            }
        }

        previewMaterials.Clear();
    }

    #endregion

    #region Backwards Movement Detection

    public bool IsMovingBackwardsWhileFacingForward()
    {
        return movingBackwardsWhileFacingForward;
    }

    private void UpdatePlayerMovementDirection()
    {
        if (playerTransform == null)
        {
            hasPreviousPlayerPosition = false;
            movingBackwardsWhileFacingForward = false;
            return;
        }

        Vector3 currentPosition = playerTransform.position;
        Vector3 movement = currentPosition - previousPlayerPosition;
        movement.y = 0f;

        Vector3 forward = playerTransform.forward;
        forward.y = 0f;

        float backwardSpeed = -Vector3.Dot(movement, forward.normalized) / Time.deltaTime;
        movingBackwardsWhileFacingForward = hasPreviousPlayerPosition
            && movement.sqrMagnitude > 0.0001f
            && forward.sqrMagnitude > 0.0001f
            && backwardSpeed > 0.60f;

        previousPlayerPosition = currentPosition;
        hasPreviousPlayerPosition = true;
    }

    #endregion

    #region Object Highlighting and Pickup

    [Header("Item Selection Materials")]
    [SerializeField] private Material highlightMaterial;
    [SerializeField, Min(0f)] private float pickupRange = 2f;
    private GameObject highlightedObject;
    private Renderer highlightedRenderer;
    private Material[] originalMaterials;

    private void FindObjectToPickUp()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            RestoreHighlightedObject();
            return;
        }

        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f));
        GameObject targetObject = GetPickupTarget(ray);

        if (targetObject != highlightedObject)
        {
            RestoreHighlightedObject();
            HighlightObject(targetObject);
        }

        if (targetObject != null && inventoryManager.heldItem == null &&
            Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            RestoreHighlightedObject();
            inventoryManager.heldItem = targetObject;
            inventoryManager.heldItem.GetComponent<Rigidbody>().isKinematic = true;
            inventoryManager.heldItem.GetComponent<Rigidbody>().useGravity = false;
        }
    }

    private GameObject GetPickupTarget(Ray ray)
    {
        if (!Physics.Raycast(ray, out RaycastHit hit, pickupRange)) return null;

        ObjectController controller = hit.collider.GetComponent<ObjectController>();
        return controller != null && controller.canBePickedUp
            ? hit.collider.gameObject
            : null;
    }

    private void HighlightObject(GameObject targetObject)
    {
        if (targetObject == null || highlightMaterial == null) return;

        Renderer targetRenderer = targetObject.GetComponent<Renderer>();
        if (targetRenderer == null) return;

        originalMaterials = targetRenderer.sharedMaterials;
        Material[] highlightedMaterials = new Material[originalMaterials.Length];
        for (int i = 0; i < highlightedMaterials.Length; i++)
        {
            highlightedMaterials[i] = highlightMaterial;
        }

        targetRenderer.sharedMaterials = highlightedMaterials;
        highlightedObject = targetObject;
        highlightedRenderer = targetRenderer;
    }

    private void RestoreHighlightedObject()
    {
        if (highlightedRenderer != null && originalMaterials != null)
        {
            highlightedRenderer.sharedMaterials = originalMaterials;
        }

        highlightedObject = null;
        highlightedRenderer = null;
        originalMaterials = null;
    }

    #endregion
}
