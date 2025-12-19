using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HeneGames.CommonDevelopmentTools.Examples
{
    public class ColorChanger : MonoBehaviour
    {
        private Material material;
        private float timer;
        private float timer2;

        public Color normalColor = Color.red;
        public Color seeColor = Color.green;
        public Color closestColor = Color.cyan;

        void Start ()
        {
            MeshRenderer _meshRenderer = GetComponent<MeshRenderer>();
            material = _meshRenderer.material;
        }

        private void Update()
        {
            if(timer2 > 0f)
            {
                timer2 -= Time.deltaTime;
            }
            else
            {
                if (timer > 0f)
                {
                    timer -= Time.deltaTime;
                }
                else
                {
                    material.color = normalColor;
                }
            }
        }

        public void ChangeColor()
        {
            if(timer2 <= 0f)
            {
                material.color = seeColor;
                timer = 0.05f;
            }
        }

        public void ChangeColorNearest()
        {
            material.color = closestColor;
            timer2 = 0.05f;
        }
    }
}