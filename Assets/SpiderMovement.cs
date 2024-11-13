using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SpiderMovement : MonoBehaviour
{
    public Transform player;
    private NavMeshAgent navMeshAgent;
    private Animation animationComponent;

    // Start is called before the first frame update
    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        animationComponent = GetComponent<Animation>();

        animationComponent["Walk"].wrapMode = WrapMode.Loop();
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player != null){
            navMeshAgent.SetDestination(player.position);
        }

        if (navMeshAgent.velocity.magnitude > 0.1f){
            if (!animationComponent.isPlaying || animationComponent.IsPlaying("Idle")){
                animationComponent.CrossFade("Walk");
            }
            // animationComponent.SetBool("isWalking", true);
        } else if (!animationComponent.isPlaying || animationComponent.IsPlaying("Walk")){
            animationComponent.CrossFade("Idle");
            // animationComponent.SetBool("isWalking", false);
        }
    }
}
