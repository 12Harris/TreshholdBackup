using System.Collections.Generic;
using UnityEngine;

namespace HeneGames.CommonDevelopmentTools.Examples
{
    public class GetRandomClipExample : MonoBehaviour
    {
        [SerializeField] private AudioClip randomClip;
        [SerializeField] private List<AudioClip> clipList = new List<AudioClip>();

        private void Start()
        {
            randomClip = DevelopmentTools.GetRandomClipFromList(clipList);
        }
    }
}