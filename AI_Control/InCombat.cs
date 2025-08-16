using Combat;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

namespace AI_Control
{
    public class InCombat : MonoBehaviour, IState
    {

        Fighter fighter;
        GameObject player;
        

        

        public void Awake()
        {
            fighter = GetComponent<Fighter>();
            player = GameObject.FindWithTag("Player");

        }
        public void ExitState()
        {
            
            fighter.Cancel();

        }

        public void RunState()
        {
            fighter.Attack(player);
            
            

        }


    }


}
