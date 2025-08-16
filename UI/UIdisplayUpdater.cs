using Core;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;

namespace UI
{
    public class UIdisplayUpdater : MonoBehaviour
    {
        private TextMeshPro textToUpdate;
       
        

        public void Awake()
        {
            textToUpdate = GetComponent<TextMeshPro>();
           
        }


        //for floats
        public void UIupdate(float amt)
        {
            textToUpdate.text = amt.ToString();

        }


    }
    






}