using AI_Control;
using System.Collections;
using System.Collections.Generic;
using UI;
using Unity.Collections;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using WorldMGT;

namespace Core
{
    public class Health : MonoBehaviour
    {
        [SerializeField] float health = 100f;
        public float Healthamt { get { return health; } }

        [SerializeField] float DeleteTime = 10f;

        [SerializeField] bool destroy = false; // editor only

        [SerializeField] Transform healthDisplay;

        float deathTimer = 0f;
        bool isDead = false;

       
  
        private void Start()
        {
            healthDisplay.GetComponent<UIdisplayUpdater>().UIupdate(health); // must have a ui Element on object to use this -- this to start the display
        }

        private void Update()
        {
            if (destroy) { Die(); } // editor only to destroy AIs

            if (!isDead) return;
            deathTimer += Time.deltaTime;
            if(deathTimer >= DeleteTime)
            {
                Destroy(gameObject); return;

            }

        }



        public void TakeDamage(float damage)
        {
            health = Mathf.Max(health - damage, 0);
            if (health == 0)
            {
                Die();

            }
            healthDisplay.GetComponent<UIdisplayUpdater>().UIupdate(health); // must have a ui Element on object to use this
            

        }
        public void AddHealth(float amt)
        {
            health = Mathf.Min(health + amt, 100);
            
        }

        private void Die()
        {
            if (isDead) return;
            isDead = true;
            GetComponent<Animator>().SetTrigger("Die"); 
            GetComponent<ActionScheduler>().CancelCurrentAction(); // will cancel movment and fighting 

        }
        public bool IsDead()
        {

            return isDead;


        }





    }
}
