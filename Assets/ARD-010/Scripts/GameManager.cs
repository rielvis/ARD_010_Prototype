using System;
using TMPro;
using UnityEngine.UI;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public enum GameState {Start, Setting, Pass, Playing, End}
    public GameState gameState;
    public enum PlayerTurn {PlayerA, PlayerB}
    public PlayerTurn playerTurn;

    [Header("Player")]
    public Transform playerTransform;

    [Header("Input")]
    public InputActionAsset InputActions;
    private InputAction debugButton;

    [Header("UI Elements")]
    public GameObject headerPanel;
    public TMP_Text headerText;
    public GameObject playerIndicator;
    public TMP_Text playerLetter;
    public GameObject centrePanel;
    public TMP_Text centreText;
    public GameObject bottomPanel;
    public GameObject bpBeginButton;
    public GameObject bpPassButton;
    public GameObject bpRestartButton;

    [Header("Game Colours")]
    public Color playerAColor;
    public Color playerBColor;
    public Color gameColor;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
        playerTransform = GameObject.Find("Main Camera").transform;
        debugButton = InputSystem.actions.FindAction("Debug");

        SetGSStart();
        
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
        else if (gameState == GameState.Pass)
        {
            // Passing state
        }
        else if (gameState == GameState.Playing)
        {
            // Do mid-game stuff, what should happen WHILE players are playing?
            /// Mid-game UI with info-text and buttons to trigger player passover
            /// During one player's turn, they cannot peek at the other side.
        }
        else if (gameState == GameState.End)
        {
            // Do end-game stuff, what should happen AFTER players finish?
            /// End-game UI with resulting text and buttons to restart
        }
    }

    public void SetGSStart()
    {
        SetGameState(GameState.Start);
        // ResetPuzzles();
    }
    
    public void SetGSSetting()
    {
        SetGameState(GameState.Setting);
    }

    public void SetGSPass()
    {
        if (gameState != GameState.Pass)
        {
            SetGameState(GameState.Pass);
        
            // Switch player turn during pass
            // if (playerTurn == PlayerTurn.PlayerA)
            // {
            //     playerTurn = PlayerTurn.PlayerB;
            // }
            // else if (playerTurn == PlayerTurn.PlayerB)
            // {
            //     playerTurn = PlayerTurn.PlayerA;
            // }
            playerTurn = playerTurn == PlayerTurn.PlayerB ? PlayerTurn.PlayerA : PlayerTurn.PlayerB;

        }
        else if (gameState == GameState.Pass)
        {
            // Return to playing
            SetGameState(GameState.Playing);
        }
    }
    public void SetGSPlaying()
    {
        SetGameState(GameState.Playing);
    }

    public void SetGSEnd()
    {
        SetGameState(GameState.End);
    }

    // public void ShowUI()
    // {
    //     canvas.gameObject.SetActive(true);
    // }

    // public void HideUI()
    // {
    //     canvas.gameObject.SetActive(false);
    // }

    void SetGameState(GameState state)
    {
        gameState = state;
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (playerTurn == PlayerTurn.PlayerA)
        {
            // UI panels are playerA colors
        }
        else
        {
            // UI panels are playerB colors
        }
        
        if (gameState == GameState.Start)
        {
            headerPanel.SetActive(true);
            headerText.text = "ARD-010 Prototype";

            playerIndicator.SetActive(true);
            playerLetter.text = "";

            centrePanel.SetActive(true);
            centreText.text = "Welcome to ARD-010 Prototype!\nSID: 2500162\n\nThis is a small prototype of a pass-and-play AR game where you and one other player are on opposite sides of a wall. You must work together to solve various puzzles to complete the game.\n\nTap 'BEGIN' to start";

            bottomPanel.SetActive(true);
            bpBeginButton.SetActive(true);
            bpPassButton.SetActive(false);
            bpRestartButton.SetActive(false);
        }
        else if (gameState == GameState.Setting)
        {
            // We are setting the puzzle root down.
            /// Once placed, it cannot be moved and we can begin playing.

            headerPanel.SetActive(true);
            headerText.text = "Scan the room and tap where you want to place the puzzle.";

            playerIndicator.SetActive(true);
            playerLetter.text = "";

            centrePanel.SetActive(false);
            bottomPanel.SetActive(false);
        }
        else if (gameState == GameState.Pass)
        {
            // Do pause stuff
            headerPanel.SetActive(true);
            headerText.text = "ARD-010 Prototype";

            playerIndicator.SetActive(true);
            playerLetter.text = "";

            centrePanel.SetActive(true);
            centreText.text = "Passing to other player...";

            bottomPanel.SetActive(true);
            bpPassButton.SetActive(true);
            bpBeginButton.SetActive(false);
            bpRestartButton.SetActive(false);
        }
        else if (gameState == GameState.Playing)
        {
            // Do mid-game stuff, what should happen WHILE players are playing?
            /// Mid-game UI with info-text and buttons to trigger player passover
            
            headerPanel.SetActive(true);
            headerText.text = "Current Player:";

            playerIndicator.SetActive(true);
            playerLetter.text = playerTurn == PlayerTurn.PlayerA ? "A" : "B";

            centrePanel.SetActive(false);

            bottomPanel.SetActive(true);
            bpPassButton.SetActive(true);
            bpBeginButton.SetActive(false);
            bpRestartButton.SetActive(false);
        }
        else if (gameState == GameState.End)
        {
            // Do end-game stuff, what should happen AFTER players finish?
            /// End-game UI with resulting text and buttons to restart
            headerPanel.SetActive(true);
            headerText.text = "ARD-010 Prototype";

            playerIndicator.SetActive(true);
            playerLetter.text = "";

            centrePanel.SetActive(true);
            centreText.text = "You've completed the game!\n\nPress 'RESTART' to reset and play again!";

            bottomPanel.SetActive(true);
            bpRestartButton.SetActive(true);
            bpPassButton.SetActive(false);
            bpBeginButton.SetActive(false);
        }
    }
}
