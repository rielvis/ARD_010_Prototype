using UnityEngine;

public class OutOfBoundsDetector : MonoBehaviour
{
    public GameManager gameManager;
    public Collider sideA;
    public Collider sideB;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider area)
    {
        if (area == sideA && gameManager.playerTurn == GameManager.PlayerTurn.PlayerA)
        {
            gameManager.gameState = gameManager.previousGameState;
        }
        else if (area == sideB && gameManager.playerTurn == GameManager.PlayerTurn.PlayerB)
        {
            gameManager.gameState = gameManager.previousGameState;
        }
    }

    private void OnTriggerExit(Collider area)
    {
        if (area == sideA && gameManager.playerTurn == GameManager.PlayerTurn.PlayerA)
        {
            gameManager.SetGSOutOfBounds();
        }
        else if (area == sideB && gameManager.playerTurn == GameManager.PlayerTurn.PlayerB)
        {
            gameManager.SetGSOutOfBounds();
        }
    }
}
