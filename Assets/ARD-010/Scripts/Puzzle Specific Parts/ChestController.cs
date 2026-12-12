using UnityEngine;

public class ChestController : MonoBehaviour
{
    
    public Keypad wordKeypad;
    public GameObject codeboxKey;
    public bool isLocked;
    public GameObject lid;

    [Header("Unlock Light")]
    [SerializeField] private Renderer chestUnlockLight;
    public Material noLight;
    public Material greenLight;
    public Material yellowLight;
    public Material redLight;

    // Update is called once per frame
    void Update()
    {
        if (wordKeypad.isLocked)
        {
            isLocked = true;
            chestUnlockLight.material = noLight;
            lid.GetComponent<ObjectController>().canBePickedUp = false;
            codeboxKey.SetActive(false);
        }
        else
        {
            isLocked = false;
            chestUnlockLight.material = greenLight;
            lid.GetComponent<ObjectController>().canBePickedUp = true;
            codeboxKey.SetActive(true);
        }
    }
}
