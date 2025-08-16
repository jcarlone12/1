using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Devlopment
{


    public class WanderVisual : MonoBehaviour
    {
        [Tooltip("Must Match Wander script radius")]
        [SerializeField] float radius = 5f; // must match wander script will not be reading from there due to this only being for editor purposes

        private void OnDrawGizmos()
        {
            Gizmos.DrawWireSphere(transform.position, radius);


        }





    }






}
