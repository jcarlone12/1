using Crops;
using Movment;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Core;
using System.ComponentModel;

namespace AI_Control
{
    public class AIGather : MonoBehaviour, IState
    {
        Transform crops;

        Mover mover;
        AIOveread aiOveread;
        Transform dropOffPoint;
        Transform target;

        
        

        private void Awake()
        {
            aiOveread = GetComponent<AIOveread>();
            mover = GetComponent<Mover>();
            
        }
        private void Start()
        {
            crops = aiOveread.Crops;
            dropOffPoint = aiOveread.HomeData.transform.GetChild(0);
        }

        public void RunState() // run State Operations
        {
            
            PickTarget();
            StartGather();
            
        }

        public void ExitState() // Run Clean Up ops 
        {
            
        }

        public void StartGather()
        {
            if(target == null) { return; }
            bool isInrange = Vector3.Distance(transform.position, target.position) < 1f;
            if(!isInrange )
            {
                mover.StartMoveAction(target.position, .5f);
                if(target != dropOffPoint && !target.GetComponent<Grow>().Harvestable)
                {
                    target = null;

                }
            }
            else
            {
                mover.Cancel();
                if(target == dropOffPoint)
                {
                    aiOveread.HomeData.AddtoCIS(aiOveread.CInv);
                    aiOveread.AddCropInv(-aiOveread.CInv);
                    target = null;
                    return;

                }
                target.GetComponent<Grow>().Harvest();
                aiOveread.AddCropInv(1);
                aiOveread.ToolDecay(); 
                target = dropOffPoint;
            }

        }
       public void PickTarget()
        {
            if (target != null) { return; }
            if (HarvestableCrops().Count <= 0) { return; }
            int TID = Random.Range(0, HarvestableCrops().Count);
            target = HarvestableCrops()[TID].transform;
            //Debug.Log(target.name + target.position); - enable to see target picked
        }

        List<Grow> HarvestableCrops()
        {
            List<Grow> cropList = new List<Grow>();
            foreach (Grow crop in crops.GetComponentsInChildren<Grow>())
            {

                if (crop.Harvestable) 
                {
                    cropList.Add(crop);
                    
                }
                else continue;
            }
            return cropList;
        }
        
        public bool CropsAreHarvestable()
        {
            if(HarvestableCrops().Count > 0)
            {
                return true;

            }
            return false;

        }

        public void ReturnToDropoff() // use to return home and dropoff if no longer in gather mode
        {
            
            target = dropOffPoint;
            mover.StartMoveAction(target.position, .5f);
            if(Vector3.Distance(transform.position, target.position) < 1f)
            {
                aiOveread.HomeData.AddtoCIS(aiOveread.CInv);
                aiOveread.AddCropInv(-aiOveread.CInv);

            }
        }

    }

}

