using Combat;
using Core;
using Movment;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using WorldMGT;

namespace AI_Control
{
    public class AI_Controller_Tax : MonoBehaviour
    {
        // this script directly interacts with the homedata and halldata scripts to change values

        [SerializeField] List<GameObject> homes;
        [SerializeField] Transform homeOverhead;
        [SerializeField] float movefraction;
        [SerializeField] GameObject townHall;
        [SerializeField] float collectionTimer = 0; // timer that determins when to move and collect taxes
        [SerializeField] float fleeingSpeed = .75f;
        [SerializeField] float combatSafteyDistance = 15f;

        float taxRate = .1f;

        int i = 0; // indexer for collections


        GameObject player;
        Health health;
        Mover mover;
        
        Vector3 startPos;


        private void Awake()
        {
            

            mover = GetComponent<Mover>();
            health = GetComponent<Health>(); 
           
            startPos = transform.position;
            player = GameObject.FindWithTag("Player");
            homeOverhead = GameObject.FindGameObjectWithTag("Homes_Overhead").transform;
            townHall = GameObject.FindGameObjectWithTag("TownHall");

        }

        private void Start()
        {
            IntilizeHomeList(); //in this state homes are only added in start would need to be added in eleswhere for future versions

            StartCoroutine(TaxRecalc()); // every 5 seconds a calaulation is made in regards to the taxes owed on each home

        }

        private void Update()
        {
            if(health.IsDead()) { return; }
            UpdateTimers();
            if (player != null && player.GetComponent<Fighter>().Isattacking && IsInRangeCombat(player.transform.position))
            {

                FleeCombat(); // run if attacked will stay at flee area untill collection time

            }
            else if (collectionTimer > 100) 
            {
                Collection();

            }
            else
            {
                mover.StartMoveAction(startPos, .5f); // move back to default pos

            }




        }

        void FleeCombat() // to flee if attacked by the player will stop at the end of the map
        {
            
            Vector3 dirToplayer = transform.position - player.transform.position;
            Vector3 newDest = transform.position + dirToplayer.normalized * 10f; // using 10f as a safe disance to move to 10f away from the player
            mover.StartMoveAction(newDest, fleeingSpeed);

        }


        void UpdateTimers()
        {
            collectionTimer += Time.deltaTime;
        
        }

        void IntilizeHomeList()
        {
            for (int i = 0; i < homeOverhead.childCount; i++)
            {
                homes.Add(homeOverhead.GetChild(i).gameObject);

            }

        }

        IEnumerator TaxRecalc()
        {
            WaitForSeconds wait = new WaitForSeconds(5f);

            while(true)
            {
                yield return wait; // 5 seconds in bewteen tax calculations 
                foreach (GameObject home in homes)
                {

                    int cropsInhome = home.GetComponent<HomeData>().CropsinStorage;
                    float tax = cropsInhome * taxRate; 
                    int taxI = Convert.ToInt32((float) tax); // float cast into actual amount to be taken
                    home.GetComponent<HomeData>().TaxRecal(taxI); // tax rate is set in the home here

                    Debug.Log("Tax Rate: " + home.name + " TAX " + taxI + " CIS  "+ cropsInhome);
                    
                }

            }

        }

        void Collection()
        {
            if(collectionTimer < 100) { return; }
            if (i >= homes.Count)
            {
                i = 0;
                collectionTimer = 0;
                mover.StartMoveAction(startPos, .5f);
                return;

            }
            mover.StartMoveAction(homes[i].transform.GetChild(1).transform.position, .5f);
            if ( i < homes.Count && IsInRange(homes[i].transform.GetChild(1).transform.position))
            {
                homes[i].GetComponent<HomeData>().PayTax(); // called in homedata to readjust for taxes no protection from negitve values
                townHall.GetComponent<TownHallData>().CropsAdjst(homes[i].GetComponent<HomeData>().TaxOwed);
                i++;

            }

        }


        bool IsInRange(Vector3 target) // for homes and collecting
        {
            if (Vector3.Distance(transform.position, target) < 2f)
            {
                return true;
            }
            else { return false; }
        }

        bool IsInRangeCombat(Vector3 target) // for combat purposes
        {
            if (Vector3.Distance(transform.position, target) < combatSafteyDistance)
            {
                return true;
            }
            else { return false; }
        }

    }

}

