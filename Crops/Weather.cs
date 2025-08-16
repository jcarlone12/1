using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Crops
{
    
    public class Weather : MonoBehaviour
    {
        [SerializeField] float timer = 1;
        [Tooltip("Wold Timer For Weather")]
        [SerializeField] float growingInc = 10;
        [Tooltip("Incraments in which crops will grow")]


        private void Update()
        {
            timer += Time.deltaTime;
           
            if(timer >= growingInc)
            {
                if(NonHarvestableCrops() == null) { return; } // do not move forward if all crops are currently grown
                ResetCrop(CropList());// all crops are reset to will grow as false -- this can be moved to other aspects of the code but works here due to the harvestable bool preventing bugs - crops stay in this state till end of timer
                ChangeCropsToGrowabele(CropsSelected(NonHarvestableCrops(), SelectionAmt()));
                WeatherChange();
                timer = 0;
            }



        }

        void WeatherChange() 
        {

            foreach (Grow crop in GetComponentsInChildren<Grow>())
            {

                if (!crop.Harvestable && !crop.Isgrowing && crop.Willgrow)
                {
                    crop.StartGrow();
                }
                else continue;
            }

        }

        float WeatherToday()
        {
            int selection = Random.Range(1,4);

            Debug.Log("Selection" +  selection);// DEBUG

            switch (selection)
            {
                case 1:
                    return .25f;
                case 2:
                    return .5f;
                case 3:
                    return 1f;

            }

            return 0f;

        }
        
        int SelectionAmt()
        {
            int selection = Convert.ToInt32(NonHarvestableCrops().Count * WeatherToday());
            return selection;

        }

        List<Grow> CropList() // returns list of all crops not being used
        {
            List<Grow> cropList = new List<Grow>();


            foreach(Grow crop in GetComponentsInChildren<Grow>())
            {
                cropList.Add(crop);

            }

            return cropList;

        }

        List<Grow> NonHarvestableCrops() // Oppisite of Meathod AI uses to see what it can pick
        {
            List<Grow> cropList = new List<Grow>();
            foreach (Grow crop in GetComponentsInChildren<Grow>())
            {

                if (!crop.Harvestable && !crop.Isgrowing)
                {
                    cropList.Add(crop);

                }
                else continue;
            }
            if(cropList.Count <= 0) { return null; }
            return cropList;
        }

        List<Grow> CropsSelected(List<Grow> growableCrops, int selectionAmt)
        {
            if(selectionAmt < 0 || growableCrops == null) { return null; } // when using this funcrion must retrun if it is returning a null list

            List<int> indexs = new List<int>();

            List<Grow> cropsSelected = new List<Grow>();

            while(indexs.Count < selectionAmt)
            {
                int index = Random.Range(0, growableCrops.Count);
                if (!indexs.Contains(index))
                {
                    indexs.Add(index);
                    cropsSelected.Add(growableCrops[index]);

                }

            }

            return cropsSelected;

        }

        void ChangeCropsToGrowabele(List<Grow> cropsSlected) //crops that were picked to grow 
        {
            if(cropsSlected == null) return;

            foreach (Grow c in cropsSlected)
            {
                c.Growable(true);

            }
        }

        void ResetCrop(List<Grow> cropsMasterlist) //reset all crops
        {

            if (cropsMasterlist == null) return;

            foreach (Grow c in cropsMasterlist)
            {
                c.Growable(false);

            }



        }

       
    }

}

