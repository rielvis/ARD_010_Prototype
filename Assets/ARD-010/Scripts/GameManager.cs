using UnityEngine;

public class GameManager : MonoBehaviour
{
    public enum GameState {Start, Playing, End}
    public GameState gameState;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameState = GameState.Start;
    }

    // Update is called once per frame
    void Update()
    {
        if (gameState == GameState.Start)
        {
            Debug.Log("Start...");
            // Do pre-game stuff, what should happen BEFORE players start playing?
            /// Pre-game UI with introductory text and buttons to get started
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
}
