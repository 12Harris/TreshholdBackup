using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HeneGames.CommonDevelopmentTools.Examples
{
    public class FieldOfViewExample : MonoBehaviour
    {
        [SerializeField] private FieldOfView fieldOfView;

        private void Update()
        {
            //Always remember ask this before do anything. fieldOfView.visibleTargets can be 0 and nearestTarget can be null
            if (fieldOfView.SeesSometing)
            {
                //Go throught all visible targets
                for (int i = 0; i < fieldOfView.visibleTargets.Count; i++)
                {
                    //If target have ColorChanger component, change color
                    if (fieldOfView.visibleTargets[i].TryGetComponent<ColorChanger>(out ColorChanger _colorChanger))
                    {
                        _colorChanger.ChangeColor();
                    }
                }

                //Nearest target change color
                if (fieldOfView.nearestTarget.TryGetComponent<ColorChanger>(out ColorChanger _colorChangerNearest))
                {
                    _colorChangerNearest.ChangeColorNearest();
                }
            }
        }
    }
}