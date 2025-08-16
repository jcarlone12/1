using Movment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace AI_Control
{
    class GuardingBehavior : MonoBehaviour, IState
    {
        Transform guardingPos;
        Mover mover;
        AIControllerGuards controllerGuards;

        private void Awake()
        {
            mover = GetComponent<Mover>();
            controllerGuards = GetComponent<AIControllerGuards>();
            guardingPos = controllerGuards.Guardingpos; 

        }

        public void ExitState()
        {
            // NOOP
        }

        public void RunState()
        {
            mover.StartMoveAction(guardingPos.position, .5f);

        }



        public void ReassignPosition(Transform newPos) // to reassign guarding position
        {
            guardingPos = newPos;
        }
    }
}
