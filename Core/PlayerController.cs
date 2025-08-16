using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Movment;
using Crops;
using Combat;
using AI_Control;
using UnityEngine.SceneManagement;



namespace Core
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] float speedFraction = 1f;
        [SerializeField] int cropsInv = 0; // Crops Picked up by Player
        [SerializeField] int gold = 0;

        [Tooltip("Must Manually add to know guard Locations which affect the players actions, the is the parent game obj to all the guards")]
        [SerializeField] Transform guardsOverhead;
        
        
        Health health;

        private void Awake()
        {
            health = GetComponent<Health>();



        }

        private void Update()
        {
            if (health.IsDead())
            {
                Reload();
            }
            if (InteractWithCombat()) return;
            if (Gather()) return;
            if(InteractWithMovment()) return;
            
        }

        private bool InteractWithCombat()
        {
            RaycastHit[] hits = Physics.RaycastAll(GetMouseRay()); // wherever our mouse is pointig we are casting a ray on the screen

            foreach (RaycastHit hit in hits)
            {
                CombatTarget target = hit.transform.GetComponent<CombatTarget>(); //the targe is an object of this type that was hit

                if (target == null) continue;
                

                if (!GetComponent<Fighter>().CanAttack(target.gameObject))
                {
                    continue;

                }

                if (Input.GetMouseButtonDown(0)) // if we click on a compent of the target then attack
                {

                    GetComponent<Fighter>().Attack(target.gameObject);
                    Debug.Log("Hit");


                }
                return true;
            }
            return false;
        }

        private bool Gather()
        {
            RaycastHit[] hits = Physics.RaycastAll(GetMouseRay());

            foreach (RaycastHit hit in hits) 
            {
                Grow target = hit.transform.GetComponent<Grow>();
                if(target == null) continue;
                if(target.Harvestable == false) continue;
                if (Input.GetMouseButtonDown(0))
                {
                   hit.transform.GetComponent<Grow>().Harvest();
                   cropsInv++;
                    GuardsinRange();
                }

                return true;


            }
            return false;
        }

        private bool InteractWithMovment()
        {
            RaycastHit hit;
            bool hasHit = Physics.Raycast(GetMouseRay(), out hit); // store the hit in a bool
            if (hasHit)
            {
                if (Input.GetMouseButton(0))
                {
                    GetComponent<Mover>().StartMoveAction(hit.point, speedFraction);

                }
                return true;
            }
            return false;
        }

        private static Ray GetMouseRay() // shoot ray to mouse position and returns the hits
        {
            return Camera.main.ScreenPointToRay(Input.mousePosition);
        }

        void GuardsinRange() // add range to this
        {
            for (int i = 0; i < guardsOverhead.childCount; i++)
            {
                Transform currentGuard = guardsOverhead.GetChild(i);
                if (currentGuard == null) continue;
                else
                {
                    currentGuard.GetComponent<AIControllerGuards>().SawTheif();
                }

            }

        }

        private void Reload()
        {
            int currentSceneindex = SceneManager.GetActiveScene().buildIndex; 
            SceneManager.LoadScene(currentSceneindex);
        }

    }

}

