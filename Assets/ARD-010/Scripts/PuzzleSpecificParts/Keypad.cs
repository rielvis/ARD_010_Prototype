using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Keypad : MonoBehaviour
{
    [Header("Keypad Variables")]
    [SerializeField] private string[] wordCodes = {"badge", "beach", "decaf"};
    [SerializeField] private bool isNumberCode;
    [SerializeField] private string code;
    public string input;
    public bool isLocked;
    public TMP_Text numberCodeHint;
    public TMP_Text wordCodeHint;

    [Header("Managers")]
    public GameManager gameManager;
    public PuzzleManager puzzleManager;

    [Header("Input Lights")]
    [SerializeField] private Renderer[] lights = new Renderer[5];

    public Material noLight;
    public Material greenLight;
    public Material yellowLight;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isLocked = true;
        RandomiseCode();
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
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
            for (int i = 0; i < lights.Length; i++)
            {
                lights[i].material = noLight;
            }
        }
        else if (isLocked == false)
        {
            for (int i = 0; i < lights.Length; i++)
            {
                lights[i].material = greenLight;
            }
        }

        for (int i = 0; i < lights.Length; i++)
        {
            if (input.Length >= i+1 && isLocked == true)
            {
                lights[i].material = yellowLight;
            }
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
            numberCodeHint.text = code;
        }
        else if (!isNumberCode) // therefore a word code
        {
            code += wordCodes[Random.Range(0, 3)];

            if (code == wordCodes[0])
            {
                wordCodeHint.transform.localPosition = puzzleManager.badgeCircleHintPosition;
            }
            else if (code == wordCodes[1])
            {
                wordCodeHint.transform.localPosition = puzzleManager.beachCircleHintPosition;
            }
            else if (code == wordCodes[2])
            {
                wordCodeHint.transform.localPosition = puzzleManager.decafCircleHintPosition;
            }
        }
    }
}
