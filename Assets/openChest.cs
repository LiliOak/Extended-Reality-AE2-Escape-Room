using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class openChest : MonoBehaviour
{
    public GameObject closedChestObject;
    public GameObject openChestObject;
    public AudioClip clip;
    // Start is called before the first frame update

    void Start() {
        openChestObject.SetActive(false);
    }
    public void TriggerOpen() {
        AudioSource audio = GetComponent<AudioSource>();
        closedChestObject.SetActive(false);
        openChestObject.SetActive(true);
        audio.clip = clip;
        audio.Play();
        
    }
}
