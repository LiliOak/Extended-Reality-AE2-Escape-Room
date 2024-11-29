using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndGameTrigger : MonoBehaviour
{

    public GameObject wellDoneScreen;

    private void OnTriggerEnter(Collider finishPoint){
        wellDoneScreen.SetActive(true);
    }
}
