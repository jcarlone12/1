using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Movment;
using WorldMGT;
using Unity.VisualScripting;
using Core;
using Combat;
using System;
using System.IO;

namespace AI_Control

{
    public class AI_Controller : MonoBehaviour
    {
        [Tooltip("Range AI will recognize and engage in combat")]
        [SerializeField] float attackRange = 10f;
        [Tooltip("Incraments of Food Distrabution")]
        [SerializeField] float FoodDist = 20f;
        [SerializeField] float foodTimer = 0; // contstant timer for food collection

        IState currentState;

        GameObject player;
        GameObject townHall;
        TownHallData hallData;

        float timer = Mathf.Infinity; // timer for wander
        public float Timer { get { return timer; } }

        Vector3 foodBoxpos; //were AI goes to pickup food
        
        AIOveread aiOverhead;
        Health health;

        //States
        InCombat combatState;
        AIGather aiGather;
        CollectingFood collectingFood;
        CollectTools collectTools;
        Wander wander;

        

        private void Awake()
        {
            
            aiOverhead = GetComponent<AIOveread>();
            player = GameObject.FindWithTag("Player");
            townHall = GameObject.FindGameObjectWithTag("TownHall");
            hallData = townHall.GetComponent<TownHallData>();
            health = GetComponent<Health>();

            //Get all states
            combatState = GetComponent<InCombat>();
            aiGather = GetComponent<AIGather>();
            collectingFood = GetComponent<CollectingFood>();
            wander = GetComponent<Wander>();
            collectTools = GetComponent<CollectTools>();

        }
        private void Start()
        {

            foodBoxpos = aiOverhead.HomeData.transform.GetChild(0).position;
            currentState = wander;
        }

        private void Update()
        {
            if (health.IsDead())
            {
                GetComponent<AIOveread>().HomeData.RemoveFromList(this.gameObject); // remove from the list
                return;
            }
            RunStateMachine();
            UpdateTimers();
            Debug.Log($"Current State: {this}  {currentState}"); // check states in log

            
        }

        public void TimerReset() // to reset the timer from outside of this class
        {
            timer = 0;
        }

        void UpdateTimers()
        {

            timer += Time.deltaTime;
            foodTimer += Time.deltaTime;
            
        }
        bool StartHarvest()
        {
            
            if(aiOverhead.Hastool == false) { return false; }
            if(!aiGather.CropsAreHarvestable() && aiOverhead.CInv <= 0)
            {   
                return false;
            }
            else
            {
                return aiOverhead.CheckStatus(); //sets limit to stop collecting this is a potential area for further addations
            }
         
        }

        bool IsInRange(Vector3 target)
        {
            if(Vector3.Distance(transform.position, target) < 2f)
            {
                return true;
            }
            else { return false; }
        }

        public bool SetCollection() // ai attempt to collect food
        {
            if(IsInRange(foodBoxpos) && foodTimer >= FoodDist)
            {
                foodTimer = 0;
                return false;
            }
            if(foodTimer >= FoodDist && !IsInRange(foodBoxpos)) 
            {
                return true;
            }
            else
            {   
                return false;
            }
        }

        private bool ToolCheck() // for state machine this will have to be bool only 
        {
            if (!hallData.ToolCheck()) { return false; }
            if(aiOverhead.Hastool == false)
            {
                
                return true;
            }
            else
            {

                return false;
            }
        }

        bool IsInRangeCombat(Vector3 target)
        {
            if (Vector3.Distance(transform.position, target) < attackRange)
            {
                return true;
            }
            else { return false; }
        }

        bool EnterCombat() // start combat state
        {
            if(player != null && IsInRangeCombat(player.transform.position) && GetComponent<Fighter>().CanAttack(player) && player.GetComponent<Fighter>().Isattacking)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        //state Machine
        private IState StateReturn()
        {
            if(health.IsDead()) return null; // if dead returns a null value which then defaults to no action 
            if(EnterCombat())
            {
                return combatState;

            }
            else if (SetCollection())
            {
                return collectingFood;
            }
            else if (ToolCheck())
            {
                return collectTools; 

            }
            else if (StartHarvest())
            {
                return aiGather;

            }
            else
            {
                return wander;
            }
            
        }

        private void RunStateMachine()
        {
            
            if(currentState == null)
            {
                return;          
            }
            if(currentState != StateReturn())
            {
                currentState.ExitState(); //this has to be an instant action will only run one time
                currentState = StateReturn();
            }
            if(currentState != null)
            {
                currentState.RunState();
            }
            
        }

        //called by unity
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);

        }



    }

}

