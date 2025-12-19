using UnityEngine;

namespace HeneGames.CommonDevelopmentTools.Examples
{
    public class GetObjectLayerMaskNameExample : MonoBehaviour
    {
        [SerializeField] private string layerName;

        private void Start()
        {
            layerName = DevelopmentTools.GetObjectLayerMaskName(gameObject);
        }
    }
}