using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WorldMGT;

namespace AI_Control
{

    public class AIOveread : MonoBehaviour
    {

        // used for workers of both cities not all data will be used by both workers
        [SerializeField] bool hasTool;
        public bool Hastool {get {return hasTool; } }

        [Tooltip("You Must Manually assign this for any starting AI")]
        [SerializeField] HomeData homeData; // must assigin in start for starting AI
        public HomeData HomeData { get { return homeData; } }
        [SerializeField] int cInv = 0;
        public int CInv { get { return cInv; } }
      
        [SerializeField] Transform crops;
        public Transform Crops { get { return crops; } }

        [Tooltip("Tools lose -1 for each crop harvested will be destroyed at 0")]
        [SerializeField] int toolDuib;

        
        
        //note removed roles roles will run off seperate scripts and controllers

        private void Awake()
        {
            
            if(homeData == null)
            {
                Debug.Log("AI " + this + " Has not been assigned a Home"); // this code is coming before there is a home assigned
            }
            crops = GameObject.FindGameObjectWithTag("CropOverhead").GetComponent<Transform>(); 
        }

        public void AddCropInv(int amt)
        {

           cInv += amt;

        }

        public void SetHome(HomeData homeToadd)
        {
            homeData = homeToadd;

        }
        public bool CheckStatus() // return bool currently determines weather there will be a harvest or not 
        {
            if (homeData.CropsinStorage <= 100) { return true; }
            else { return false; }

        }
        public void PickTool()
        {
            hasTool = true;
            toolDuib = 2; // tool duribality must be set when picked up
        }

        public void ToolDecay() 
        {
            
            toolDuib -= 1;
            if (toolDuib <= 0) { hasTool = false; return; }

        }

    }

}



