using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.XR.Interaction.Toolkit;

public class SpiderMovement : MonoBehaviour
{
    public Transform player;
    private NavMeshAgent navMeshAgent;
    private Animation animationComponent;
    
    public AudioClip spiderSound;
    private AudioSource audioSource;
    private bool audioPlaying;

    public XRBaseController rightController;
    public XRBaseController leftController; 
    [Range(0, 1)] public float hapticIntensity = 0.5f;
    public float hapticDuration = 0.2f;
    private bool hapticsTriggered;

    // Start is called before the first frame update
    void Start()
    {
        audioPlaying = false;
        hapticsTriggered = false;
        navMeshAgent = GetComponent<NavMeshAgent>();
        animationComponent = GetComponent<Animation>();
        audioSource = GetComponent<AudioSource>();

        audioSource.clip = spiderSound;
        audioSource.playOnAwake = false;

        animationComponent["walk"].wrapMode = WrapMode.Loop;
    }

    // Update is called once per frame
    void Update()
    {
        if (player != null)
        {
            navMeshAgent.SetDestination(player.position);
        }


        if (navMeshAgent.velocity.magnitude > 0.1f){
            audioPlaying = false;
            hapticsTriggered = false;
            if (!animationComponent.isPlaying || animationComponent.IsPlaying("idle"))
            {
                animationComponent.CrossFade("walk", 0.2f);
            }
        } else {

            if (audioPlaying == false){
                audioSource.Play();
                audioPlaying=true;
            }

            if (!hapticsTriggered)
            {
                rightController.SendHapticImpulse(hapticIntensity, hapticDuration);
                leftController.SendHapticImpulse(hapticIntensity, hapticDuration);
                hapticsTriggered = true; 
            }

            if (!animationComponent.isPlaying || animationComponent.IsPlaying("walk"))
            {
                animationComponent.CrossFade("idle");
            }
        }
    }
}
