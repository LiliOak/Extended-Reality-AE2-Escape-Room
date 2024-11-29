using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class canasappear : MonoBehaviour
{
    public GameObject endScreen;
    // Start is called before the first frame update
    public float delay = 20.0f;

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
        if (endScreen != null)
        {
            endScreen.SetActive(true);
        }
        else
        {
            Debug.LogWarning("Target object is not assigned!");
        }
    }
}
