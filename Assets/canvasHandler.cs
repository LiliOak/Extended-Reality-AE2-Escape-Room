using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // Required for the Input System

public class canvasHandler : MonoBehaviour
{
    public GameObject contentWarning;
    public GameObject endScreen;
    // Start is called before the first frame update
    public float delay = 5.0f;

    private void Start()
    {
        // Start the coroutine to enable the GameObject after the delay
        StartCoroutine(EnableObjectAfterDelay());
    }

    private IEnumerator EnableObjectAfterDelay()
    {
        // Wait for the specified delay
        yield return new WaitForSeconds(delay);

        // Enable the target GameObject
        if (contentWarning != null)
        {
            contentWarning.SetActive(false);
        }
        else
        {
            Debug.LogWarning("Target object is not assigned!");
        }
    }
}
