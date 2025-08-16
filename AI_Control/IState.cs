using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AI_Control
{
    public interface IState
    {
        void RunState(); // preform state actions
        void ExitState(); // state cleanup these cannot be timed actions must be instintanious cleanups 

        
    }

}