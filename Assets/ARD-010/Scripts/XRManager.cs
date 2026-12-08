using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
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
    private bool isPlacingPuzzle;
    private Pose previewPose;
    private readonly List<PreviewRendererMaterials> previewMaterials = new List<PreviewRendererMaterials>();

    private sealed class PreviewRendererMaterials
    {
        public Renderer renderer;
        public Material[] originalMaterials;
        public Material[] previewMaterials;
    }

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

    void PuzzlePlacement()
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

        // Pointer means a touchscreen on the phone, or the mouse in the Editor.
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            PlacePuzzleOnAnchor();
        }
    }

    async void PlacePuzzleOnAnchor()
    {
        isPlacingPuzzle = true;
        var result = await anchorManager.TryAddAnchorAsync(previewPose);
        isPlacingPuzzle = false;

        if (!result.status.IsSuccess()) return;

        ARAnchor anchor = result.value;
        puzzleRootInstance.transform.SetParent(anchor.transform, true);
        RestoreOriginalMaterials();
        puzzleIsPlaced = true;
    }

    void SetPreviewMaterials(GameObject puzzleRoot)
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
