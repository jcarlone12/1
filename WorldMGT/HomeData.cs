using AI_Control;
using Movment;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;


namespace WorldMGT
{
    public class HomeData : MonoBehaviour
    {
        [Tooltip("Starting AI need to be placed in here manually future spawns will automatically be assigned")]
        [SerializeField] List<GameObject> villagerList;
        public List<GameObject> Villagerlist { get { return villagerList; } }

        [SerializeField] int cropsInStorage;
        [SerializeField] int taxOwed;
        [SerializeField] int homeHappiness = 10; // increased by having adequate food reduced by losing villagers affects spwan rate

        public int Homehappiness { get {  return homeHappiness; } }

        public int TaxOwed { get {  return taxOwed; } }

        public int CropsinStorage { get { return cropsInStorage; } } 

        void Awake ()
        {
            StartingPop();
            
        }

        public void TaxRecal(int amt) // used to for the tax collecter to set the amount to take from this home
        {
            taxOwed = amt; // could result in a negitve value w/out  check in update

        }

        public void PayTax()
        {
            SubtractFromCIS(taxOwed);
        }


        private void StartingPop()
        {
            foreach (GameObject villager in villagerList)
            {
                villager.GetComponent<AIOveread>().SetHome(this);
            }
        }
        
        public void AddtoCIS(int amt)
        {
            cropsInStorage += amt;
            if(cropsInStorage > 10)
            {
                adjustHappiness(1);
            }

        }
        public void addToList(GameObject itemToadd)
        {
            villagerList.Add(itemToadd);

        }
        public void SubtractFromCIS(int amt)
        {
            if(cropsInStorage > 0)
            {
                cropsInStorage -= amt;
            }
            else
            {
                Debug.Log("No Food Avail");
            }

        }
        public void RemoveFromList(GameObject itemToremove) // used for death of villagers
        {

            if (!villagerList.Contains(itemToremove)) { return; }

            villagerList.Remove(itemToremove);
            adjustHappiness(-2);
        }

        private void adjustHappiness(int amt)
        {
            homeHappiness += amt;
            if (homeHappiness > 10) //set a max
            { 
                homeHappiness = 10; 
            }
            if (homeHappiness <= 0) { homeHappiness = 0; } // to negate negitive amounts

        }

    }

}



