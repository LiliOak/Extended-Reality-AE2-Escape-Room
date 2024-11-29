using UnityEngine;
using System.Collections.Generic;

public class TransitionManager : MonoBehaviour
{
    // List of objects to scale
    public List<Transform> objectsToScale = new List<Transform>();

    private Vector3 targetScale = Vector3.one * 40f; // Default target scale
    private float duration = 3f; // Time it takes to scale up
    private bool autoStart = true; // Automatically start the animation

    private Dictionary<Transform, Vector3> initialScales = new Dictionary<Transform, Vector3>();
    private float elapsedTime = 0f;
    private bool isScaling = false;

    public List<GameObject> disappearing = new List<GameObject>(); 
    public List<GameObject> disappearAfterSccale = new List<GameObject>();
    public GameObject objectToMove;
    public GameObject locomotionHandler;
    public Transform targetPosition;
    private bool scalingComplete = false;

    public GameObject spider;

    void Start()
    {
        // Store the initial scale of each object in the list
        foreach (var obj in disappearing) {
            obj.SetActive(false);
        }
        objectToMove.transform.position = targetPosition.position;

        foreach (var obj in objectsToScale)
        {
            if (obj != null)
                initialScales[obj] = obj.localScale;
        }

        if (autoStart)
        {
            StartScaling(objectsToScale, targetScale);
        }
    }

    void Update()
    {
        if (isScaling)
        {
            AnimateScaling();
        }
        if (scalingComplete) {
            foreach (var obj in disappearAfterSccale) {
                obj.SetActive(false);
            }
        }
    }

    /// <summary>
    /// Initiates scaling for the provided list of objects.
    /// </summary>
    /// <param name="objects">List of objects to scale.</param>
    /// <param name="scale">The target scale to animate to.</param>
    public void StartScaling(List<Transform> objects, Vector3 scale)
    {
        objectsToScale = objects;
        targetScale = scale;


        initialScales.Clear();
        foreach (var obj in objectsToScale)
        {
            if (obj != null)
                initialScales[obj] = obj.localScale; // Reset initial scales
        }

        elapsedTime = 0f; // Reset elapsed time
        isScaling = true;
    }

    private void AnimateScaling()
    {
        if (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / duration); // Normalized time (0 to 1)

            foreach (var obj in objectsToScale)
            {
                if (obj != null && initialScales.ContainsKey(obj))
                {
                    // Lerp from the initial scale to the target scale
                    obj.localScale = Vector3.Lerp(initialScales[obj], targetScale, t);
                }
            }
        }
        else
        {
            // Animation completed
            foreach (var obj in objectsToScale)
            {
                if (obj != null)
                {
                    obj.localScale = targetScale;
                }
            }
            isScaling = false;
            scalingComplete = true;
            StopScaling();
        }
    }

    /// <summary>
    /// Stops the scaling animation.
    /// </summary>
    public void StopScaling()
    {
        spider.SetActive(true);
        locomotionHandler.SetActive(true);
        scalingComplete = true;


        foreach (var obj in disappearAfterSccale)
        {
            obj.SetActive(false);
        }
    }
}
