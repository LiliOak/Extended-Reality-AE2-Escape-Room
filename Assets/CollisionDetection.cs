// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using Oculus.Haptics;

// public class CollisionDetection : MonoBehaviour
// {
//     // Assign both clips in the Unity editor
//     public HapticClip clip1;
//     private HapticClipPlayer player;
//     public GameObject objectToMove;
//     public Transform targetPosition;

//     // Start is called before the first frame update
//     private void OnCollisionEnter(Collision other) {
//         Debug.Log("Buzz!");
//         PlayHapticClip1();
//         StartCoroutine(ResetObject());
//     }

//     private void OnCollisionExit(Collision other) {
//         Debug.Log("No buzz.");
//         StopHaptics();
//     }


//     private System.Collections.IEnumerator ResetObject() {
//         yield return new WaitForSeconds(2f);

//         if (objectToMove != null)
//         {
//             objectToMove.transform.position = targetPosition.position;
//             Debug.Log("Object moved");
//         }
//     }

//     void Awake()
//     {
//         player = new HapticClipPlayer(clip1);
//     }

//     public void PlayHapticClip1()
//     {
//        player.Play(Controller.Left);
//     }

//     public void StopHaptics()
//     {
//         player.Stop();
//     }
// }
