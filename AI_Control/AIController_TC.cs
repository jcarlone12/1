using Combat;
using Core;
using Movment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using WorldMGT;

namespace AI_Control
{
    public class AIController_TC: MonoBehaviour
    {
        //Order Of Ops _ Engage in Combat with Player _ Go to Work for daily work period _ collect food from town hall at alloted times _ set working for as long as ore is available or could set work hours which would affect happiness. 

        // memory info oreshed pickup location, howmuch ore they have in their inventory, where they pickup food, how much food they is in the storage, where the player is/Player aggersion 


        [Tooltip("Range AI will recognize and engage in combat")]
        [SerializeField] float attackRange = 10f;
        [Tooltip("Incraments of Food Distrabution")]
        [SerializeField] float FoodDist = 20f;
        [SerializeField] float foodTimer = 0; // contstant timer for food collection
        [SerializeField] int oreHeld = 0;


        
        [SerializeField] Transform workStation;
        [SerializeField] Transform orePickup;

        [SerializeField] float workTimer = 30f;

        IState currentState;

        Vector3 foodBoxpos;
        

        GameObject player;
        OreStorage oreStorage;

        AIOveread aiOverhead;
        Health health;




        


        private void Awake()
        {

            aiOverhead = GetComponent<AIOveread>();
            player = GameObject.FindWithTag("Player");
            oreStorage = GameObject.FindWithTag("ToolCityHall").GetComponent<OreStorage>(); 
            health = GetComponent<Health>();
   
        }

        private void Start()
        {
            foodBoxpos = aiOverhead.HomeData.transform.GetChild(0).position; // if   getting from homes
           // currentState = null; // states TBD


        }

        private void Update() // testing bools 
        {



        }

        //state bools













        //State Machine
        private IState StateReturn()
        {
            if (health.IsDead()) return null; // if dead returns a null value which then defaults to no action 

            return currentState;

        }

        private void RunStateMachine()
        {

            if (currentState == null)
            {
                return;
            }
            if (currentState != StateReturn())
            {
                currentState.ExitState(); //this has to be an instant action will only run one time
                currentState = StateReturn();
            }
            if (currentState != null)
            {
                currentState.RunState();
            }

        }




        bool IsInRange(Vector3 target)
        {
            if (Vector3.Distance(transform.position, target) < 2f)
            {
                return true;
            }
            else { return false; }
        }

        // State Returns
        
        // On working AI moves to work location works for a set amount of time then moves to town hall for drop off - then back to ore pickup 










    }
}
