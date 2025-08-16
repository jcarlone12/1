using Core;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

namespace Movment
{

    public class Mover : MonoBehaviour, IAction
    {
        [SerializeField] float maxSpeed = 5.66f;

        private NavMeshAgent agent;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();


        }

        private void Update()
        {
            UpdateAnimator();

        }
        public void StartMoveAction(Vector3 destiation, float speedFraction)
        {
            GetComponent<ActionScheduler>().StartAction(this);
            MoveTo(destiation, speedFraction);


        }




        public void MoveTo(Vector3 target, float speedFraction)
        {

            agent.speed = maxSpeed * Mathf.Clamp01(speedFraction);
            agent.destination = target;
            agent.isStopped = false;

        }

        public void Cancel()
        {
            agent.isStopped = true;
        }

        private void UpdateAnimator()
        {
            Vector3 volicity = agent.velocity;
            Vector3 localVolicity = transform.InverseTransformDirection(volicity); // convert to local from global

            float speed = localVolicity.z;
            GetComponent<Animator>().SetFloat("ForwardSpeed", speed); // will send information to the blender 

        }





    }



}


