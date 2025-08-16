using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Build.Reporting;
using UnityEngine;



namespace Crops
{
    public class Grow : MonoBehaviour
    {
        [SerializeField] bool willGrow = false;
        [SerializeField] bool harvestable = false;
        [SerializeField] bool isGrowing = false;
        public bool Isgrowing { get { return isGrowing; } }
        public bool Harvestable { get { return harvestable; } }
        public bool Willgrow { get { return willGrow; } }  
        [Tooltip("Grow time for for each Phase of Growth takes 5 phases")]
        [SerializeField] float growTime = 2f;



        
        public void StartGrow()
        {

            StartCoroutine(RunGrow());
        }

        IEnumerator RunGrow() // cannot be called in Update
        {
            isGrowing = true;
            for (int i = 0; i < 5; i++)
            {

                yield return new WaitForSeconds(growTime);
                GrowCrops();

            }
            isGrowing= false;
            harvestable = true;

        }


        void GrowCrops()
        {
            Vector3 currentPos = transform.position;

            Vector3 newPos = new Vector3(currentPos.x, currentPos.y + .1f, currentPos.z);

            transform.position = newPos;

            
        }

        public void Harvest()  
        {
            
            Vector3 currentPos = transform.position;
            Vector3 newPos = new Vector3(currentPos.x, currentPos.y - .5f, currentPos.z);
            transform.position = newPos;
            harvestable = false;
        }

        public void Growable(bool willgrow)
        {

            this.willGrow = willgrow;
        }



    }

}
