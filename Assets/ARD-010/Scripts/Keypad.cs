using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class Keypad : MonoBehaviour
{
    [SerializeField] private string code;
    public string input;
    public bool isLocked;

    public GameManager gameManager;

    public ARRaycastManager raycastManager;
    readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isLocked = true;
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        raycastManager = GameObject.Find("XR Origin").GetComponent<ARRaycastManager>();
    }

    // Update is called once per frame
    void Update()
    {
        KeyPressDetection();

        /// If the inputted sequence matches the code, the keypad unlocks
        /// Else, the input resets and the code is wrong
        
        if (input.Length >= code.Length & isLocked == true)
        {
            if (input == code)
            {
                Debug.Log("Correct code!");
                input = "";
                isLocked = false;

                gameManager.SetGSEnd();
            }
            else
            {
                Debug.Log("Wrong code!");
                input = "";
                isLocked = true;
            }
        }
    }

    void KeyPressDetection()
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
