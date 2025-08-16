using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace WorldMGT
{
    class WorldPrices : MonoBehaviour
    {
        [SerializeField] float toolCost = 10f;
        public float Toolcost { get { return toolCost; } }
        [SerializeField] float cropCost = 1f;
        public float Cropcost { get { return cropCost; } }






    }
}
