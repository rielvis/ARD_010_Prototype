using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class Keypad : MonoBehaviour
{
    [Header("Keypad Variables")]
    [SerializeField] private string[] wordCodes = {"badge", "beach", "decaf"};
    [SerializeField] private bool isNumberCode;
    [SerializeField] private string code;
    public string input;
    public bool isLocked;
    public TMP_Text codeHint;

    [Header("Other")]
    public ChestController chest;

    [Header("Managers")]
    public GameManager gameManager;
    public ARRaycastManager raycastManager;
    readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    [Header("Input Lights")]
    [SerializeField] private Renderer light1;
    [SerializeField] private Renderer light2;
    [SerializeField] private Renderer light3;
    [SerializeField] private Renderer light4;
    [SerializeField] private Renderer light5;

    public Material noLight;
    public Material greenLight;
    public Material yellowLight;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isLocked = true;
        RandomiseCode(); //also being run when the code is revealed...
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        raycastManager = GameObject.Find("XR Origin").GetComponent<ARRaycastManager>();
    }

    // Update is called once per frame
    void Update()
    {
        KeyPressDetection();
        InputLights();

        /// If the inputted sequence matches the code, the keypad unlocks
        /// Else, the input resets and the code is wrong
        
        if (input.Length >= code.Length & isLocked == true)
        {
            if (input == code)
            {
                Debug.Log("Correct code!");
                input = "";
                isLocked = false;

                if (isNumberCode)
                {
                    gameManager.SetGSEnd();
                }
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
                input += hit.collider.gameObject.GetComponent<KeypadButton>().character;
                Debug.Log(input);
        }
    }

    void InputLights()
    {
        if (input.Length == 0 && isLocked == true)
        {
            light1.material = noLight;
            light2.material = noLight;
            light3.material = noLight;
            light4.material = noLight;
            light5.material = noLight;
        }
        else if (isLocked == false)
        {
            light1.material = greenLight;
            light2.material = greenLight;
            light3.material = greenLight;
            light4.material = greenLight;
            light5.material = greenLight;
        }
        
        if (input.Length >= 1 && isLocked == true)
        {
            light1.material = yellowLight;
        }
        
        if (input.Length >= 2 && isLocked == true)
        {
            light2.material = yellowLight;
        }

        if (input.Length >= 3 && isLocked == true)
        {
            light3.material = yellowLight;
        }

        if (input.Length >= 4 && isLocked == true)
        {
            light4.material = yellowLight;
        }

        if (input.Length >= 5 && isLocked == true)
        {
            light5.material = yellowLight;
        }
    }

    public void RandomiseCode()
    {
        if (isNumberCode)
        {
            for (int i = 0; i < 5; i++)
            {
                code += Random.Range(1, 10).ToString();
            }
            Debug.Log(code);
            codeHint.text = code;
        }
        else
        {
            code += wordCodes[Random.Range(0, 3)];
        }
    }
}
