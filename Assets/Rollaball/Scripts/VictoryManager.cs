using UnityEngine;

public class VictoryManager : MonoBehaviour
{
    public Light victoryLight; // Assign the light in the Inspector
    public GameObject transitionManager;
    

    private void Start()
    {
        // Ensure the light is turned off at the start of the game
        if (victoryLight != null)
        {
            victoryLight.enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the collider object is tagged as "Ball" and if we haven't triggered victory yet
        if (other.gameObject.CompareTag("Ball"))
        {
            TriggerVictory();
        }
    }

    private void TriggerVictory()
    {

        // Activate the Victory Light
        if (victoryLight != null)
        {
            victoryLight.enabled = true;
        }

        Debug.Log("Victory light activated!");
        transitionManager.SetActive(true);
    }
}
