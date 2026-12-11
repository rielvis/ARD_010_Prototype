using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class Codebox : MonoBehaviour
{
    public GameObject keypadCodeHint;
    public Keypad keypad;

    [Header("Managers")]
    public InventoryManager inventoryManager;
    public ARRaycastManager raycastManager;
    readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
        // When we tap on the codebox with the key object selected, the keypadCodeHint is revealed

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        keypadCodeHint.SetActive(false);
        inventoryManager = GameObject.Find("InventoryManager").GetComponent<InventoryManager>();
        raycastManager = GameObject.Find("XR Origin").GetComponent<ARRaycastManager>();
    }

    // Update is called once per frame
    void Update()
    {
        CodeboxPressDetection();
    }

    void CodeboxPressDetection()
    {
        if (Pointer.current == null || !Pointer.current.press.wasPressedThisFrame) return;

        Vector2 screenPosition = Pointer.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Debug.Log($"Hit: {hit.collider.gameObject.name}");
            if (hit.collider.name == "Codebox" && inventoryManager.heldItem.name == "Key")
            {
                keypadCodeHint.SetActive(true);
                keypad.RandomiseCode();
            }
        }
    }
}
