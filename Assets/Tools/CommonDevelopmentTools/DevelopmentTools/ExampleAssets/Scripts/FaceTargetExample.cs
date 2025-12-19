using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HeneGames.CommonDevelopmentTools.Examples
{
    public class FaceTargetExample : MonoBehaviour
    {
        public Transform arrow;
        public Transform target;

        [Range(1f, 10f)]
        public float aimSpeed = 5f;

        private void Update()
        {
            DevelopmentTools.FaceTarget(arrow, target, aimSpeed);
        }
    }
}