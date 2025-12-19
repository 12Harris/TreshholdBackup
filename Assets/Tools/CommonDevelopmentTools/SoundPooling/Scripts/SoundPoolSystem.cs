using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace HeneGames.CommonDevelopmentTools.SoundPooling
{
    public class SoundPoolSystem : MonoBehaviour
    {
        #region Singleton

        public static SoundPoolSystem instance;
        private void Awake()
        {
            if (instance)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
        }

        #endregion

        [SerializeField] private AudioMixerGroup mixerGroup;

        private int currentSource;
        private List<AudioSource> audioSources = new List<AudioSource>();

        private void Start()
        {
            for (int i = 0; i < 30; i++)
            {
                GameObject _ob = new GameObject("AudioSource_" + i);
                _ob.AddComponent(typeof(AudioSource));
                _ob.AddComponent(typeof(SoundPoolItem));
                _ob.transform.parent = transform;

                AudioSource _audioSource = _ob.GetComponent<AudioSource>();
                audioSources.Add(_audioSource);
                _audioSource.dopplerLevel = 0f;
                _audioSource.outputAudioMixerGroup = mixerGroup;

                SoundPoolItem _soundManagerItem = _ob.GetComponent<SoundPoolItem>();
                _soundManagerItem.SetupOriginalParent(transform);

                _ob.SetActive(false);
            }
        }

        public void PlaySound(AudioClip _soundToPlay, Vector3 _pos, float _volume = 1f, float _pitch = 1f, float _spatialBlend = 1f, float _dopplerLevel = 1f, Transform _soundTransform = null)
        {
            if (_soundToPlay == null)
                return;

            AudioSource _currentAudioSource = audioSources[CurrentSourceIndex()];
            _currentAudioSource.gameObject.SetActive(true);

            if (_currentAudioSource.isPlaying)
            {
                _currentAudioSource.Stop();
            }

            _currentAudioSource.transform.position = _pos;
            _currentAudioSource.transform.parent = _soundTransform;
            _currentAudioSource.volume = _volume;
            _currentAudioSource.pitch = _pitch;
            _currentAudioSource.spatialBlend = _spatialBlend;
            _currentAudioSource.dopplerLevel = _dopplerLevel;

            if(_soundToPlay != null)
            {
                _currentAudioSource.PlayOneShot(_soundToPlay);
            }
        }

        public void PlayRandomSoundFromArray(AudioClip[] _soundArray, Vector3 _pos, float _volume = 1f, float _pitch = 1f, float _spatialBlend = 1f, float _dopplerLevel = 1f, Transform _soundTransform = null)
        {
            if (_soundArray.Length == 0)
                return;

            int _randomSoundIndex = Random.Range(0, _soundArray.Length);
            AudioClip _soundToPlay = _soundArray[_randomSoundIndex];

            AudioSource _currentAudioSource = audioSources[CurrentSourceIndex()];
            _currentAudioSource.gameObject.SetActive(true);

            if (_currentAudioSource.isPlaying)
            {
                _currentAudioSource.Stop();
            }

            _currentAudioSource.transform.position = _pos;
            _currentAudioSource.transform.parent = _soundTransform;
            _currentAudioSource.volume = _volume;
            _currentAudioSource.pitch = _pitch;
            _currentAudioSource.spatialBlend = _spatialBlend;
            _currentAudioSource.dopplerLevel = _dopplerLevel;
            _currentAudioSource.PlayOneShot(_soundToPlay);
        }

        private int CurrentSourceIndex()
        {
            for (int i = 0; i < audioSources.Count; i++)
            {
                if (audioSources[i].gameObject.activeSelf == false)
                {
                    return i;
                }
            }

            if (currentSource < audioSources.Count - 1)
            {
                currentSource += 1;
                return currentSource;
            }
            else
            {
                currentSource = 0;
                return currentSource;
            }
        }
    }
}
