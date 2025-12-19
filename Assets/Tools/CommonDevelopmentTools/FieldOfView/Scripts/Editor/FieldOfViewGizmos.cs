using UnityEngine;
using UnityEditor;

namespace HeneGames.CommonDevelopmentTools
{
    [CustomEditor(typeof(FieldOfView))]
    public class FieldOfViewGizmos : Editor
    {
        private void OnSceneGUI()
        {
            //Setup things
            FieldOfView _visionScript = (FieldOfView)target;
            Handles.color = _visionScript.GizmosColor;
            Vector3 _currentPosition = _visionScript.transform.position;

            //Draw visible targets
            foreach (Transform _visibleTarget in _visionScript.visibleTargets)
            {
                Handles.DrawLine(_currentPosition, _visibleTarget.transform.position);
            }

            //Draw nearest target
            Transform _nearestTarget = _visionScript.nearestTarget;
            if (_nearestTarget != null)
            {
                Collider _targetCollider = _nearestTarget.GetComponent<Collider>();

                float _colliderBoundX = _targetCollider.bounds.size.x;
                float _colliderBoundY = _targetCollider.bounds.size.y;
                float _colliderBoundZ = _targetCollider.bounds.size.z;

                float _colliderBoundsTogether = _colliderBoundX + _colliderBoundY + _colliderBoundZ;
                float _avarageColliderBound = _colliderBoundsTogether / 3f;

                Handles.DrawWireArc(_nearestTarget.position, Vector3.up, _nearestTarget.forward, 360f, _avarageColliderBound);
            }

            //Draw view arc
            Handles.DrawWireArc(_currentPosition, _visionScript.transform.up, _visionScript.transform.forward, _visionScript.viewAngle, _visionScript.viewDistance);
            Handles.DrawWireArc(_currentPosition, _visionScript.transform.up, _visionScript.transform.forward, -_visionScript.viewAngle, _visionScript.viewDistance);

            //Draw left view line
            float _angleRadians = (_visionScript.viewAngle + 90f) * Mathf.Deg2Rad;
            Vector3 _relativeCirclePoint = new Vector3(Mathf.Cos(_angleRadians), 0f, Mathf.Sin(_angleRadians)) * _visionScript.viewDistance;
            Vector3 _rotatedCirclePoint = _visionScript.transform.rotation * _relativeCirclePoint;
            Vector3 _finalCirclePoint = _currentPosition + _rotatedCirclePoint;
            Handles.DrawLine(_currentPosition, _finalCirclePoint);

            //Draw right view line
            float _angleRadians2 = (-_visionScript.viewAngle + 90f) * Mathf.Deg2Rad;
            Vector3 _relativeCirclePoint2 = new Vector3(Mathf.Cos(_angleRadians2), 0f, Mathf.Sin(_angleRadians2)) * _visionScript.viewDistance;
            Vector3 _rotatedCirclePoint2 = _visionScript.transform.rotation * _relativeCirclePoint2;
            Vector3 _finalCirclePoint2 = _currentPosition + _rotatedCirclePoint2;
            Handles.DrawLine(_currentPosition, _finalCirclePoint2);
        }
    }
}