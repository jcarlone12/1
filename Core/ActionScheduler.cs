using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Core
{
    public class ActionScheduler : MonoBehaviour
    {

        IAction currentAction;


        public void StartAction(IAction action)
        {

            if (currentAction == action) { return; }
            if (currentAction != null)
            {

                currentAction.Cancel(); // if our action is null then it cancels current action which is currently implmeneted in mover

            }

            currentAction = action;

        }

        public void CancelCurrentAction()
        {

            StartAction(null);

        }




    }

}
