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

    private bool playing; 
    private bool isIdle = false; 

    [Header("Haptic Feedback Settings")]
    public XRBaseController rightController; 
    public XRBaseController leftController; 
    [Range(0, 1)] public float maxHapticIntensity = 1.0f;
    public float hapticDuration = 0.1f; 
    public float intensityIncreaseRate = 0.1f; 
    private float currentHapticIntensity = 0.0f; 
    private float idleTime = 0.0f; 

    void Start()
    {
        playing = false;
        navMeshAgent = GetComponent<NavMeshAgent>();
        animationComponent = GetComponent<Animation>();
        audioSource = GetComponent<AudioSource>();

        audioSource.clip = spiderSound;
        audioSource.playOnAwake = false;
        audioSource.loop = true; 

        animationComponent["walk"].wrapMode = WrapMode.Loop;
    }

    void Update()
    {
        if (player != null)
        {
            navMeshAgent.SetDestination(player.position);
        }

        if (navMeshAgent.velocity.magnitude > 0.1f)
        {
            if (audioSource.isPlaying)
            {
                audioSource.Stop();
            }

            isIdle = false;
            idleTime = 0.0f;
            currentHapticIntensity = 0.0f;
            StopHapticFeedback();
            
            if (!animationComponent.isPlaying || animationComponent.IsPlaying("idle"))
            {
                animationComponent.CrossFade("walk", 0.2f);
            }
        }
        else
        {
            
            if (!isIdle)
            {
                isIdle = true;
                idleTime = 0.0f; 
                if (!audioSource.isPlaying)
                {
                    audioSource.Play();
                }
            }

            idleTime += Time.deltaTime;
            currentHapticIntensity = Mathf.Clamp(idleTime * intensityIncreaseRate, 0, maxHapticIntensity);

            TriggerHapticFeedback(currentHapticIntensity);

            if (!playing)
            {
                audioSource.Play(); 
                playing = true;  
            }

            
            if (!animationComponent.isPlaying || animationComponent.IsPlaying("walk"))
            {
                animationComponent.CrossFade("idle");
            }
        }
    }

    void TriggerHapticFeedback(float intensity)
    {
        if (rightController != null)
        {
            rightController.SendHapticImpulse(intensity, hapticDuration);
        }

        if (leftController != null)
        {
            leftController.SendHapticImpulse(intensity, hapticDuration);
        }
    }

    void StopHapticFeedback()
    {
        if (rightController != null)
        {
            rightController.SendHapticImpulse(0, 0); 
        }

        if (leftController != null)
        {
            leftController.SendHapticImpulse(0, 0);
        }
    }
}