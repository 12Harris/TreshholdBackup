using System.Collections.Generic;
using UnityEngine;

namespace HeneGames.CommonDevelopmentTools
{
    public static class DevelopmentTools
    {
        public static void GetGameobjectChildsToList(GameObject _ob, List<GameObject> _childs)
        {
            Transform[] gameObjects = _ob.GetComponentsInChildren<Transform>();

            for (int i = 0; i < gameObjects.Length; i++)
            {
                if (i > 0)
                {
                    _childs.Add(gameObjects[i].gameObject);
                }
            }
        }

        public static void FaceTarget(Transform _rotateObject, Transform _target, float _rotateSpeed)
        {
            Vector3 _direction = (_target.position - _rotateObject.position).normalized;
            Quaternion _lookRotation = Quaternion.LookRotation(new Vector3(_direction.x, 0, _direction.z));
            _rotateObject.rotation = Quaternion.Slerp(_rotateObject.rotation, _lookRotation, Time.deltaTime * _rotateSpeed);
        }

        public static string GetObjectLayerMaskName(GameObject _object)
        {
            int _layer = _object.layer;
            string _layerName = LayerMask.LayerToName(_layer);
            return _layerName;
        }

        public static AudioClip GetRandomClipFromList(List<AudioClip> _audioClips)
        {
            int _randomIndex = Random.Range(0, _audioClips.Count);

            for (int i = 0; i < _audioClips.Count; i++)
            {
                if (_randomIndex == i)
                {
                    return _audioClips[i];
                }
            }

            return null;
        }

        public static string[] GetSelectedLayersNames(LayerMask _layerMask)
        {
            List<string> _layerNames = new List<string>();

            for (int i = 0; i < 32; i++)
            {
                if ((_layerMask.value & (1 << i)) != 0)
                {
                    _layerNames.Add(LayerMask.LayerToName(i));
                }
            }

            return _layerNames.ToArray();
        }
    }
}