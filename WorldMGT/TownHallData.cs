using System.Collections;
using System.Collections.Generic;
using UI;
using Unity.VisualScripting;
using UnityEngine;


namespace WorldMGT
{
    public class TownHallData : MonoBehaviour
    {
        //Prices
        WorldPrices worldPrices;
       


        //For Stats
        [SerializeField] int tools;
        [SerializeField] int crops;
        [SerializeField] float gold;


        //Timers
        [SerializeField] float purchaseTimer = 0;

        //For GOs
        [Tooltip("Current Tax Collecter in the instance")]
        [SerializeField] GameObject taxCollector;
        [Tooltip("Prefab for tax Collector to be spawned")]
        [SerializeField] GameObject newCollector;
        [SerializeField] GameObject spawnPostion;


        //UI must be added manually in the editor
        UIupdater_townhall uiUpdater;
        [SerializeField] Transform uichild;
        int indexGold = 1;
        int indexCrops = 3;
        int indexTools = 5;

        //salaries
        float collectorSalary = 10f;

        private void Awake()
        {
            uiUpdater = uichild.GetComponent<UIupdater_townhall>();

        }

        private void Start()
        {
            worldPrices = GetComponent<WorldPrices>();

            //updater changes the string [] that is connected to the UI script 1 - gold 3 - crops 5 - tools, UI is then updated whenever any of the amts are changed in their prospective functions
            uiUpdater.ShowText();
            uiUpdater.ChangeAmt(indexGold, gold);
            uiUpdater.ChangeAmt(indexCrops, crops);
            uiUpdater.ChangeAmt(indexTools, tools);
            
        }

        private void Update()
        {
            PurchaseTimerinc();
            SpawnTaxCollector();
            MakePurchases();

            


        }


        private void SpawnTaxCollector()
        {


            if (taxCollector == null && gold >= collectorSalary)
            {

                taxCollector = Instantiate(newCollector, spawnPostion.transform.position, Quaternion.identity); // tax collector currently spawns automatically at a defualt position for editing 
                GoldAdjust(collectorSalary);

            }
        }

        private void MakePurchases()
        {
            if (purchaseTimer >= 100) // purchase logic
            {
                if (crops >= 10)
                {
                    float incomeAmt = 10f * worldPrices.Cropcost;

                    GoldAdjust(incomeAmt);
                    CropsAdjst(-10);
                    Debug.Log("crops sold");
                }
                if (tools <= 50)
                {
                    float orderPrice = 10f * worldPrices.Toolcost;
                    if (orderPrice > gold) { purchaseTimer = 0; return; }
                    GoldAdjust(-orderPrice);
                    ToolsAdjust(10);
                    Debug.Log("tools Purchased");
                }
                purchaseTimer = 0;
            }

        }


        private void PurchaseTimerinc()
        {
            purchaseTimer += Time.deltaTime;

        }

        public void ToolsAdjust(int amt)
        {
            if (tools <= 0) { return; }
            tools += amt;
            uiUpdater.ChangeAmt(indexTools,tools); // hard coded indexs are where the amt livs on the textbox to be updated


        }

        public void CropsAdjst(int amt)
        {
            if(amt <=0 && crops <= 0) { return; }
            crops += amt;
            uiUpdater.ChangeAmt(indexCrops, crops);

        }

        public void GoldAdjust(float amt) // Will allow Negitive amounts
        {
            gold += amt;
            uiUpdater.ChangeAmt(indexGold, gold);

        }

        public bool ToolCheck()
        {
            if (tools <= 0) { return false; }
            return true;

        }



    }

}