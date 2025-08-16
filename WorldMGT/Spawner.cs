using AI_Control;
using Core;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.PlasticSCM.Editor.WebApi;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;



namespace WorldMGT
{

    public class Spawner : MonoBehaviour
    {

        // The Spawner will spawn villagers up to a maximum amout when it reaches the max amount it will then spawn a villger in the home that is designated to inherit next from it
        // In the current state the neighbor home were expansion will be made must be manually assigned by the devloper
        // This will occasinally cause an overspawn in its current state possibally due to the oppisite home spawning timing

        [SerializeField] GameObject spawnTemplate;
        [SerializeField] int foodToexpand = 2;
        [SerializeField] HomeData homeData;
        [SerializeField] int maxPerHome = 5;
        [SerializeField] int moodToexpand = 7;
        [Tooltip("Where to sort Spawned AI in the inspector")]
        [SerializeField] Transform parentGameobject;
        [SerializeField] HomeData neighborHome;
        [Tooltip("Must meet the food to expand amount and the Happiness requirment")]
        [SerializeField] bool isSpawnable;
        public bool Isspawnable { get { return isSpawnable; } }

        [SerializeField] Spawner neighborSpawner;

     
        int x = 0;


        private void Awake()
        {
         
            neighborSpawner = neighborHome.GetComponentInChildren<Spawner>();
        }


        private void Update()
        {
            SpawnCheck();
            Spawn();
            
        }

        void Spawn()
        {
            if(homeData.CropsinStorage > foodToexpand && homeData.Villagerlist.Count < maxPerHome && isSpawnable)
            {
                GameObject villagerTobe = Instantiate(spawnTemplate, transform.position, Quaternion.identity);
                villagerTobe.GetComponent<AIOveread>().SetHome(homeData);
                villagerTobe.name = "Villager" + Convert.ToString(x) + homeData.name;
                villagerTobe.transform.parent = parentGameobject;
                x++;
                homeData.addToList(villagerTobe);
                homeData.AddtoCIS(-foodToexpand);
             

            }
            else if(homeData.CropsinStorage > foodToexpand && homeData.Villagerlist.Count >= maxPerHome && isSpawnable)
            {
                if(neighborSpawner.isSpawnable == false) { return; }
                GameObject villagerTobe = Instantiate(spawnTemplate, transform.position, Quaternion.identity);
                villagerTobe.GetComponent<AIOveread>().SetHome(neighborHome);
                villagerTobe.name = "Villager" + Convert.ToString(x) + neighborHome.name; // assign name for editor
                villagerTobe.transform.parent = parentGameobject;
                x++;
                neighborHome.addToList(villagerTobe); //add to neighbor
                homeData.AddtoCIS(-foodToexpand);
                isSpawnable = false; //turn off spawning after last villager is spawned


            }


        }
        
        void SpawnCheck()
        {
            if(homeData.Villagerlist.Count < maxPerHome && homeData.Homehappiness >= moodToexpand)
            {

                isSpawnable = true;
            }
            else
            {
                isSpawnable = false;
            }
        }



    }




}

