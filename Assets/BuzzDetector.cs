using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Oculus.Haptics;

public class BuzzDetector : MonoBehaviour
{
    // Assign both clips in the Unity editor
    public HapticClip clip1;
    private HapticClipPlayer player;
    public GameObject objectToMove;
    public Transform targetPosition;
    public GameObject grabbable;

    // Start is called before the first frame update
    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.CompareTag("Buzzwire"))
        {
            Debug.Log("Buzz!");
            PlayHapticClip1();
            StartCoroutine(ResetObject());
            grabbable.SetActive(false);
        }
        if (other.gameObject.CompareTag("Goal")) {
            Debug.Log("Win!");
            grabbable.SetActive(false);
        }
    }

    private void OnTriggerExit(Collider other) {
    if (other.gameObject.CompareTag("Buzzwire"))
    {
        Debug.Log("No buzz.");
        StopHaptics();
    }
    }



    void Awake()
    {
        player = new HapticClipPlayer(clip1);
    }

    public void PlayHapticClip1()
    {
       player.Play(Controller.Left);
    }

    public void StopHaptics()
    {
        player.Stop();
    }

    private System.Collections.IEnumerator ResetObject() {
        yield return new WaitForSeconds(2f);

        if (objectToMove != null)
        {
            objectToMove.transform.position = targetPosition.position;
            objectToMove.transform.rotation = Quaternion.Euler(0, 0, 0);
            Debug.Log("Object moved");
            grabbable.SetActive(true);
        }
    }
}
