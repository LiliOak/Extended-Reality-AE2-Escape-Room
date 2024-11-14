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

        animationComponent["walk"].wrapMode = WrapMode.Loop;
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player != null)
        {
            navMeshAgent.SetDestination(player.position);
        }


        if (navMeshAgent.velocity.magnitude > 0.1f)
        {
            if (!animationComponent.isPlaying || animationComponent.IsPlaying("idle"))
            {
                animationComponent.CrossFade("walk", 0.2f);
            }
        }
        else
        {
            if (!animationComponent.isPlaying || animationComponent.IsPlaying("walk"))
            {
                animationComponent.CrossFade("idle");
            }
        }
    }
}
