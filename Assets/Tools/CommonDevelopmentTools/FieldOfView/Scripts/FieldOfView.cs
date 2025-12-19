using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace HeneGames.CommonDevelopmentTools
{
    public class FieldOfView : MonoBehaviour
    {
        private bool seesSometing;

        public bool SeesSometing { get { return seesSometing; } }

        public Color GizmosColor { get { return gizmosColor; } }

        [Header("Vision settings")]
        [SerializeField] private Color gizmosColor = Color.green;

        [Range(0.05f, 1f)]
        public float searchFrequency = 0.2f;

        [Range(1f, 200f)]
        public float viewDistance = 25f;

        [Range(0f, 180f)]
        public float viewAngle = 45f;

        [Header("Masks")]
        public LayerMask targetMask = 2;
        public LayerMask obstacleMask = 1;

        [Header("Targets")]
        public Transform nearestTarget;
        public List<Transform> visibleTargets = new List<Transform>();

        private void Start()
        {
            StartCoroutine(nameof(FindTargetsWithDelay), searchFrequency);
        }

        IEnumerator FindTargetsWithDelay(float _delay)
        {
            while (true)
            {
                yield return new WaitForSeconds(_delay);

                FindVisibleTargets();

                if (visibleTargets.Count > 1)
                {
                    seesSometing = true;
                    nearestTarget = GetClosestTargetFromList(visibleTargets);
                }
                else if (visibleTargets.Count > 0)
                {
                    seesSometing = true;
                    nearestTarget = visibleTargets[0];
                }
                else if (visibleTargets.Count == 0)
                {
                    seesSometing = false;
                    nearestTarget = null;
                }
            }
        }

        Transform GetClosestTargetFromList(List<Transform> _targetList)
        {
            Transform _closestTarget = null;
            float _minDistance = Mathf.Infinity;
            Vector3 _currentPos = transform.position;

            foreach (Transform _currentTarget in _targetList)
            {
                float _distanceToTarget = Vector3.Distance(_currentTarget.position, _currentPos);
                if (_distanceToTarget < _minDistance)
                {
                    _closestTarget = _currentTarget;
                    _minDistance = _distanceToTarget;
                }
            }

            return _closestTarget;
        }

        private void FindVisibleTargets()
        {
            visibleTargets.Clear();

            Collider[] _targetsInOverlapSphere = Physics.OverlapSphere(transform.position, viewDistance, targetMask);

            for (int i = 0; i < _targetsInOverlapSphere.Length; i++)
            {
                Transform _target = _targetsInOverlapSphere[i].transform;
                Vector3 _directionToTarget = (_target.position - transform.position).normalized;

                if (Vector3.Angle(transform.forward, _directionToTarget) < viewAngle)
                {
                    float _distanceToTarget = Vector3.Distance(transform.position, _target.position);
                    if (!Physics.Raycast(transform.position, _directionToTarget, _distanceToTarget, obstacleMask))
                    {
                        visibleTargets.Add(_target);
                    }
                }
            }
        }
    }
}