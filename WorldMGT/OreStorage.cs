using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WorldMGT
{


    public class OreStorage : MonoBehaviour
    {
        [SerializeField] int ore;
        public int Ore { get { return ore; } }


        public void chageOre(int amt)
        {
            ore += amt;
            if (ore <= 0) { ore = 0; }

        }

    }

}