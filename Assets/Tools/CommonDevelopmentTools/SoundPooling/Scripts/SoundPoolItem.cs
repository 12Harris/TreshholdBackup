using UnityEngine;

namespace HeneGames.CommonDevelopmentTools.SoundPooling
{
    public class SoundPoolItem : MonoBehaviour
    {
        private AudioSource audioSource;
        private Transform originalParent;

        void Start()
        {
            audioSource = GetComponent<AudioSource>();
        }

        public void SetupOriginalParent(Transform _parent)
        {
            originalParent = _parent;
        }

        void Update()
        {
            if (!audioSource.isPlaying)
            {
                transform.parent = originalParent;
                gameObject.SetActive(false);
            }
        }
    }
}