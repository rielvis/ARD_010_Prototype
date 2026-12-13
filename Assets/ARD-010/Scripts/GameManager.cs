using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public enum GameState {Start, Setting, Pass, Playing, End}
    public enum PuzzlePhase {}
        // This is used to track at what point in the puzzle we are so we know which clue to give.
        // Could be used for other things...

    [Header("Game Manager Variables")]
    public GameState gameState;
    public GameState previousGameState;
    public enum PlayerTurn {PlayerA, PlayerB}
    public PlayerTurn playerTurn;
    public float gameTimer;
    public XRManager xrmanager;

    [Header("Player")]
    public Transform playerTransform;
    public bool playerPassButtonOn;

    [Header("Puzzle")]
    public GameObject puzzleRootInstance;
    public GameObject puzzleRootPrefab;
    public PuzzleManager puzzleManager;
    public GameObject sideA;
    public GameObject sideB;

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
    public GameObject bpThrowButton;
    public GameObject bpRestartButton;

    [Header("Game Colours")]
    public Color playerAColor;
    public Color playerBColor;
    public Color gameColor;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
        xrmanager = GameObject.Find("XRManager").GetComponent<XRManager>();
        playerTransform = GameObject.Find("Main Camera").transform;

        SetGSStart();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameState == GameState.Playing || gameState == GameState.Pass) gameTimer += Time.deltaTime;
    }

    public void SetGSStart()
    {
        SetGameState(GameState.Start);
        gameTimer = 0f;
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
            playerTurn = playerTurn == PlayerTurn.PlayerB ? PlayerTurn.PlayerA : PlayerTurn.PlayerB;

        }
        else if (gameState == GameState.Pass)
        {
            // Return to playing
            SetGSPlaying();
        }
    }
    public void SetGSPlaying()
    {
        SetGameState(GameState.Playing);
        puzzleRootInstance = GameObject.Find("PuzzleRoot(Clone)");
        sideA = puzzleRootInstance.transform.Find("SideA").gameObject;
        sideB = puzzleRootInstance.transform.Find("SideB").gameObject;

        puzzleManager = puzzleRootInstance.GetComponent<PuzzleManager>();

        for (int i = 0; i < puzzleManager.wordClueObjects.Length; i++)
        {
            puzzleManager.wordClueObjects[i].GetComponent<Rigidbody>().useGravity = true;
            puzzleManager.wordClueObjects[i].GetComponent<Rigidbody>().isKinematic = false;
        }
        
        if (playerTurn == PlayerTurn.PlayerA)
        {
            //Debug.Log("Activating Side A");
            sideB.gameObject.SetActive(false);
            sideA.gameObject.SetActive(true);
        }
        
        if (playerTurn == PlayerTurn.PlayerB)
        {
            //Debug.Log("Activating Side B");
            sideB.gameObject.SetActive(true);
            sideA.gameObject.SetActive(false);
        }
        
    }

    public void SetGSEnd()
    {
        SetGameState(GameState.End);
        Destroy(puzzleRootInstance);
    }

    private void SetGameState(GameState state)
    {
        previousGameState = gameState;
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
            bpThrowButton.SetActive(false);
            bpRestartButton.SetActive(false);
        }
        else if (gameState == GameState.Setting)
        {
            // We are setting the puzzle root down.
            /// Once placed, it cannot be moved and we can begin playing.

            headerPanel.SetActive(true);
            headerText.text = "Setting puzzle...";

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
            bpPassButton.transform.Find("PassButtonText").GetComponent<TMP_Text>().text = "CONFIRM PASS";

            bpThrowButton.SetActive(false);
            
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
                // Consider some pop up text reminding you of what to do

            bottomPanel.SetActive(true);
            bpPassButton.SetActive(true);
            bpPassButton.transform.Find("PassButtonText").GetComponent<TMP_Text>().text = playerTurn == PlayerTurn.PlayerA ? "PASS TO PLAYER B" : "PASS TO PLAYER A";
            
            bpThrowButton.SetActive(true);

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
            centreText.text = 
                $"You've completed the game!\n\nIt took you {gameTimer:0.00} seconds to complete.\n\nPress 'RESTART' to reset and play again!";

            bottomPanel.SetActive(true);
            bpRestartButton.SetActive(true);
            bpPassButton.SetActive(false);
            bpBeginButton.SetActive(false);
        }
    }

    // public void ShowUI()
    // {
    //     canvas.gameObject.SetActive(true);
    // }

    // public void HideUI()
    // {
    //     canvas.gameObject.SetActive(false);
    // }
}
