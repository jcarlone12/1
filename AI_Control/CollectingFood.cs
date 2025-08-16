using AI_Control;
using Core;
using Movment;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AI_Control
{
    public class CollectingFood : MonoBehaviour, IState
    {
        [SerializeField] int healthFromfood = 25;

        [SerializeField]float moveFraction = .5f;

        Vector3 foodBoxpos;

        

        Health health;
        AIOveread aiOverhead;
        Mover mover;

        private void Awake()
        {
            health = GetComponent<Health>();
            aiOverhead = GetComponent<AIOveread>();
            mover = GetComponent<Mover>();

            
        }

        private void Start()
        {
            foodBoxpos = aiOverhead.HomeData.transform.GetChild(0).position;
        }



        public void ExitState()
        {

            if (aiOverhead.HomeData.CropsinStorage <= 0) { health.TakeDamage(healthFromfood); }
            else
            {
                health.AddHealth(healthFromfood); // add health when food was collected
                aiOverhead.HomeData.SubtractFromCIS(1);
            }
            
        }

        public void RunState()
        {
            mover.StartMoveAction(foodBoxpos, moveFraction);

           
        }
    }

}
