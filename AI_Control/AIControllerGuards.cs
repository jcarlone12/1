using Combat;
using Core;
using Movment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

namespace AI_Control
{
    class AIControllerGuards : MonoBehaviour
    {
        [SerializeField] Transform guardingPos; // to be changed with object pools in next build
        public Transform Guardingpos { get { return guardingPos; } }

        [SerializeField] bool isBodyguard = true; // weather this is a generic guard or a bodyguard used to determine assignemt
        [SerializeField] float combatRange = 10f;

        [SerializeField] bool hasAttacked = false;
        

        [SerializeField] bool hasStolen = false; // possibally clean both of these up in the state exit

        IState currentState;
        public IState Currentstate { get { return currentState; } }
      

        GameObject player;

        Health health;
        Fighter fighter;
        Mover mover;

        GameObject guardOverhead; //Parenting Object
        [SerializeField] GameObject guardingPositions;

        //States
        InCombat inCombat; // sharedstate with villagers
        GuardingBehavior guardingBehavior;


        private void Awake()
        {
            inCombat = GetComponent<InCombat>();
            guardingBehavior = GetComponent<GuardingBehavior>();
            health = GetComponent<Health>();
            mover = GetComponent<Mover>();
            fighter = GetComponent<Fighter>();
            player = GameObject.FindWithTag("Player");
            guardOverhead = GameObject.FindWithTag("GuardOverHead");
            guardingPositions = GameObject.FindWithTag("GuardingPositions");

            if (isBodyguard)
            {
                gameObject.tag = "BodyGuard";

            }
            else
            {
                gameObject.tag = "Guard";

            }

        }
        private void Start()
        {
            gameObject.transform.parent = guardOverhead.transform; // assign guards under their parent transform
            currentState = guardingBehavior;


        }

        private void Update()
        {
            if (health.IsDead()) { return; }
            if (guardingPos == null) // TEMP FIX stops null errors for bodyguards new collector will not have a bodyguard
            {
                
                guardingPos = guardingPositions.transform.GetChild(0).transform;
                currentState = guardingBehavior;
                guardingBehavior.ReassignPosition(Guardingpos);
                
            }

            if (player.GetComponent<Fighter>().Isattacking && IsInRangeCombat(player.transform.position)) // determine player aggrission
            {

                hasAttacked = true;
            }

            RunStateMachine();
           

        }

        //State Machine
        private IState StateReturn()
        {
            if (health.IsDead()) return null; // if dead returns a null value which then defaults to no action 
            if (EnterCombat())
            {
                return inCombat;
            }
            else if (AttackTheif())
            {
                return inCombat;
            }
            // need a state to enter combat if other guards are seen in combat
            else 
            {
                
                ResetAttackIndicatiors();
                return guardingBehavior;
            }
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

        //State Conditions
        bool EnterCombat()
        {
            if (IsInRangeCombat(player.transform.position) && fighter.CanAttack(player) && hasAttacked) { return true; }
            else { return false; }

        }
        bool AttackTheif()
        {
            if (IsInRangeCombat(player.transform.position) && fighter.CanAttack(player) && hasStolen) { return true; }
            else { return false; }

        }


        bool IsInRangeCombat(Vector3 target)
        {
            if (Vector3.Distance(transform.position, target) < combatRange)
            {
                return true;
            }
            else { return false; }


        }

        bool isInposRange() // to be used to determine returning to guard pos
        {
            
            if (Vector3.Distance(transform.position, guardingPos.position) < 2f)
            {
                return true;
            }
            else { return false; }
        }

        //Modify Variables
       public void SawTheif()
        {
            hasStolen = true;
        }
        public void ChangeHasAttacked() // to have other guards join in fight
        {

            hasAttacked = true;
        }

        public void ResetAttackIndicatiors()
        {
            hasStolen = false;
            hasAttacked = false;


        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(this.transform.position, combatRange);
            
        }



    }
}
