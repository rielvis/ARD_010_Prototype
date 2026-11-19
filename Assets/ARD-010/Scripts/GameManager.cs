using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public enum GameState {Start, Setting, Playing, End}
    public GameState gameState;
    public enum PlayerTurn {PlayerA, PlayerB}

    public Transform playerTransform;

    public InputActionAsset InputActions;
    private InputAction debugButton;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
        AssignVariables();
    }

    // Update is called once per frame
    void Update()
    {
        if (debugButton.WasPressedThisFrame())
        {
            Debug.Log(playerTransform.position);
        }

        if (gameState == GameState.Start)
        {
            // Do pre-game stuff, what should happen BEFORE players start playing?
            /// Pre-game UI with introductory text and buttons to get started
        }
        else if (gameState == GameState.Setting)
        {
            // We are setting the puzzle root down.
            /// Once placed, it cannot be moved and we can begin playing.
        }
        else if (gameState == GameState.Playing)
        {
            // Do mid-game stuff, what should happen WHILE players are playing?
            /// Mid-game UI with info-text and buttons to trigger player passover
        }
        else if (gameState == GameState.End)
        {
            // Do end-game stuff, what should happen AFTER players finish?
            /// End-game UI with resulting text and buttons to restart
        }
    }

    void AssignVariables()
    {
        playerTransform = GameObject.Find("Main Camera").transform;
        
        debugButton = InputSystem.actions.FindAction("Debug");

        gameState = GameState.Start;
    }
}
