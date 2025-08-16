using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using TMPro;

namespace UI
{
    class UIupdater_townhall : MonoBehaviour
    {

        private TextMeshPro _textMeshPro;

        private string[] lines =
        {
            "Gold: ",
            "GX",
            "Crops: ",
            "CX",
            "Tools: ",
            "TX"

        };

        private void Awake()
        {
            _textMeshPro = GetComponent<TextMeshPro>();


        }


        public void ShowText()
        {
            _textMeshPro.text = lines[0] + lines[1] +"\n" + lines[2] + lines[3] + "\n" + lines[4] + lines[5];

        }

        public void ChangeAmt(int index, float amt) // 1 gold 3 crops 5 tools 
        {
            lines[index] = amt.ToString();
            _textMeshPro.text = lines[0] + lines[1] + "\n" + lines[2] + lines[3] + "\n" + lines[4] + lines[5];
        }

        public void ChangeAmt(int index, int amt) //int override
        {
            lines[index] = amt.ToString();
            _textMeshPro.text = lines[0] + lines[1] + "\n" + lines[2] + lines[3] + "\n" + lines[4] + lines[5];
        }


    }
}
