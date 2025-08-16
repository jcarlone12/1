using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Core;
using Movment;

namespace Combat
{

    public class Fighter : MonoBehaviour, IAction
    {

        [SerializeField] float weaponRange = 2f;
        [SerializeField] float timeBewteenattacks = 1f;
        [SerializeField] float weaponDamage = 1f;

        [SerializeField] bool isAttacking;
        public bool Isattacking { get { return isAttacking; } }

        float timeSincelastAttack = Mathf.Infinity;
        Health target;


        private void Update()
        {
            MovetoTarget(target); // runs if there is a target controller scripts determine when and if there is a target

        }

        private void MovetoTarget(Health target)
        {
            timeSincelastAttack += Time.deltaTime;

            if (target == null || target.IsDead()) { return; }


            bool isInRange = Vector3.Distance(target.transform.position, transform.position) < weaponRange; 

            if (target != null && !isInRange)
            {
                GetComponent<Mover>().MoveTo(target.transform.position, 1f);


            }
            else
            {

                GetComponent<Mover>().Cancel();
                AttackBehivor();

            }

        }

        private void AttackBehivor()
        {
            transform.LookAt(target.transform);
            if (timeSincelastAttack > timeBewteenattacks)
            {
                TriggerAttack();
                timeSincelastAttack = 0;

            }

        }

        private void TriggerAttack()
        {
            GetComponent<Animator>().ResetTrigger("StopAttack");//reset the trigger to stop this from waiting to attack 
            GetComponent<Animator>().SetTrigger("attack"); // will trigger hit event
        }

        //animation event called within the animator
        void Hit()
        {
            if (target == null) { return; }
            target.TakeDamage(weaponDamage);

        }

        public void Attack(GameObject combatTarget)
        {
            GetComponent<ActionScheduler>().StartAction(this);
            target = combatTarget.GetComponent<Health>();
            isAttacking = true;

        }

        public void Cancel()
        {
            StopAttack();
            isAttacking = false;
            target = null;
        }

        private void StopAttack()
        {
            GetComponent<Animator>().ResetTrigger("attack"); // will trigger hit event
            GetComponent<Animator>().SetTrigger("StopAttack");
        }

        public bool CanAttack(GameObject target)
        {

            if (target == null) { return false; }
            Health targetTotest = target.GetComponent<Health>();
            return targetTotest != null && !targetTotest.IsDead();

        }




    }

}
