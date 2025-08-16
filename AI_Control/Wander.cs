using Movment;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UI.Image;

namespace AI_Control
{

    public class Wander : MonoBehaviour, IState
    {
        [Tooltip("Radius AI will wonder in")]
        [SerializeField] float radius = 5f;
        [SerializeField] float moveFraction = 1f;
        [SerializeField] float WanderTime = 3f;

        Vector3 origin;
        Vector3 randomDir;
        Vector3 newPos;
        
      

        Mover mover;

        AI_Controller controller;

        void Awake()
        {
            mover = GetComponent<Mover>();
            controller = GetComponent<AI_Controller>();
            origin = GameObject.FindGameObjectWithTag("WanderPoint").transform.position;
            
        }

        public void ExitState()
        {
            
        }


        public void RunState()
        {
            
            if(controller.Timer > WanderTime)
            {
                mover.StartMoveAction(DwellBehiavor(), moveFraction);
                controller.TimerReset();
            }
            
        }

        private Vector3 DwellBehiavor()
        {
            randomDir = Random.insideUnitCircle * radius;
            randomDir.z = randomDir.y;
            randomDir.y = 0;
            newPos = randomDir += origin;
            return newPos;

        }
    }


}
