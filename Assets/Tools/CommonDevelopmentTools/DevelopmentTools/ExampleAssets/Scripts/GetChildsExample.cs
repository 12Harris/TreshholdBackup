using System.Collections.Generic;
using UnityEngine;

namespace HeneGames.CommonDevelopmentTools.Examples
{
    public class GetChildsExample : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private List<GameObject> children = new List<GameObject>();

        private void Start()
        {
            DevelopmentTools.GetGameobjectChildsToList(root, children);
        }
    }
}