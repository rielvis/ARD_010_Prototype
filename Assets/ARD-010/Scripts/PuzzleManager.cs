using UnityEngine;

public class PuzzleManager : MonoBehaviour
{
    public GameManager gameManager;
    public Keypad finalKeypad;

    public Vector3 decafCircleHintPosition = new Vector3(-0.33f,-0.19f,0.52f);
    public Vector3 badgeCircleHintPosition = new Vector3(-0.30f,-0.059f,0.52f);
    public Vector3 beachCircleHintPosition = new Vector3(-0.36f,-0.059f,0.52f);

    public GameObject[] wordClueObjects;

    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

        for (int i = 0; i < wordClueObjects.Length; i++)
            {
                wordClueObjects[i].GetComponent<Rigidbody>().useGravity = false;
                wordClueObjects[i].GetComponent<Rigidbody>().isKinematic = true;
            }
    }

    // Update is called once per frame
    void Update()
    {
        if (finalKeypad.isLocked == false)
        {
            gameManager.SetGSEnd();
        }
    }
}
