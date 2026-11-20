using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class Keypad : MonoBehaviour
{
    [SerializeField] private string code;
    public string input;

    public ARRaycastManager raycastManager;
    readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ObjectDetection();
        /// Detect which keys are being pressed
        /// Record those key presses in a sequence
        /// If the inputted sequence matches the code, the keypad unlocks
    }

    void ObjectDetection()
    {
        if (Pointer.current == null || !Pointer.current.press.wasPressedThisFrame) return;

        Vector2 screenPosition = Pointer.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Debug.Log($"Hit: {hit.collider.gameObject.name}");
            if (hit.collider.gameObject.tag == "Button")
                input += hit.collider.gameObject.GetComponent<KeypadButton>().number;
                Debug.Log(input);
        }
    }
}
