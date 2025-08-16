using Movment;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WorldMGT;

namespace AI_Control
{

    public class CollectTools : MonoBehaviour, IState
    {
        
        float moveFraction = .5f;

        TownHallData hallData;
        Mover mover;
        GameObject townHall;
        [SerializeField] AIOveread aiOveread; // this had to be serilized due to issues of being picked up in awake

        private void Awake()
        {
            townHall = GameObject.FindGameObjectWithTag("TownHall");
            mover = GetComponent<Mover>();
            hallData = townHall.GetComponent<TownHallData>();

        }

        public void ExitState()
        {

            

        }


        public void RunState()
        {
            mover.StartMoveAction(townHall.transform.GetChild(0).position, moveFraction);
            if (Vector3.Distance(transform.position, townHall.transform.GetChild(0).position) < 2f)
            {
                aiOveread.PickTool();
                hallData.ToolsAdjust(-1);
            }
            

        }
    }

}
