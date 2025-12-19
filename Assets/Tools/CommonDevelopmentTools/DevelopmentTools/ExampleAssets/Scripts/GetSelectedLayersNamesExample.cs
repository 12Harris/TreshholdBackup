using HeneGames.CommonDevelopmentTools;
using UnityEngine;

namespace HeneGames.CommonDevelopmentTools.Examples
{
    public class GetSelectedLayersNamesExample : MonoBehaviour
    {
        public LayerMask layerMask;
        public string[] selectedLayermasks;

        private void Start()
        {
            selectedLayermasks = DevelopmentTools.GetSelectedLayersNames(layerMask);
        }
    }
}