using UnityEngine;

namespace HeneGames.CommonDevelopmentTools
{
    public class TerrainAligner : MonoBehaviour
    {
        private float smoothGroundAngle;

        [Header("Aligner Object")]
        [SerializeField] private GameObject aligner;
        [SerializeField] private LayerMask groundMask = 1;

        [Header("Terrain Snap")]
        public bool terrainSnap = true;
        public float terrainSnapSpeed = 15f;
        public float terrainSnapDistance = 2f;
        public float terrainSnapRayOffset = 1f;

        [Header("Aligment")]
        public bool terrainAligment = true;
        public float groundAlignmentSpeed = 5f;
        public float groundAlignmentDistance = 2f;
        public float groundAlignmentRaycastRadius = 1f;
        public float groundAlignmentRayOffset = 1f;
        public float maxModelAngle = 60f;

        private void Update()
        {
            TerrainSnap();

            GroundAlignment();
        }

        private void TerrainSnap()
        {
            if (terrainSnap)
            {
                Ray _rayCenter = new Ray(new Vector3(transform.position.x, transform.position.y + terrainSnapRayOffset, transform.position.z), -transform.up);
                RaycastHit _hitInfoCenter;

                if (Physics.Raycast(_rayCenter, out _hitInfoCenter, terrainSnapDistance, groundMask))
                {
                    Debug.DrawLine(_rayCenter.GetPoint(0), _hitInfoCenter.point, Color.cyan);
                    aligner.transform.position = Vector3.Lerp(aligner.transform.position, _hitInfoCenter.point, Time.deltaTime * terrainSnapSpeed);
                }
            }
            else
            {
                aligner.transform.localPosition = Vector3.Lerp(aligner.transform.localPosition, Vector3.zero, Time.deltaTime * terrainSnapSpeed);
            }
        }

        private void GroundAlignment()
        {
            if (terrainAligment)
            {
                //Ground alingnment
                Quaternion _rotation = Quaternion.FromToRotation(aligner.transform.up, GroundNormal()) * aligner.transform.rotation;

                if (smoothGroundAngle < maxModelAngle)
                {
                    Quaternion _correctRotation = Quaternion.Euler(_rotation.eulerAngles.x, 0f, _rotation.eulerAngles.z);
                    aligner.transform.localRotation = Quaternion.Lerp(aligner.transform.localRotation, _correctRotation, groundAlignmentSpeed * Time.deltaTime);
                }
                else
                {
                    aligner.transform.localRotation = Quaternion.Lerp(aligner.transform.localRotation, Quaternion.Euler(0f, 0f, 0f), groundAlignmentSpeed * Time.deltaTime);
                }

                //SmoothGroundAngle
                smoothGroundAngle = Mathf.Lerp(smoothGroundAngle, GroundAngle(), 10f * Time.deltaTime);
            }
            else
            {
                aligner.transform.localRotation = Quaternion.Lerp(aligner.transform.localRotation, Quaternion.Euler(0f, 0f, 0f), groundAlignmentSpeed * Time.deltaTime);
            }
        }

        public Vector3 GroundNormal()
        {
            Ray _rayCenter = new Ray(transform.position, -transform.up);
            Ray _rayLeft = new Ray(new Vector3(transform.position.x + groundAlignmentRaycastRadius, transform.position.y + groundAlignmentRayOffset, transform.position.z), -transform.up);
            Ray _rayRight = new Ray(new Vector3(transform.position.x - groundAlignmentRaycastRadius, transform.position.y + groundAlignmentRayOffset, transform.position.z), -transform.up);
            Ray _rayFront = new Ray(new Vector3(transform.position.x, transform.position.y + groundAlignmentRayOffset, transform.position.z + groundAlignmentRaycastRadius), -transform.up);
            Ray _rayBack = new Ray(new Vector3(transform.position.x, transform.position.y + groundAlignmentRayOffset, transform.position.z - groundAlignmentRaycastRadius), -transform.up);

            RaycastHit _hitInfoCenter;
            RaycastHit _hitInfoLeft;
            RaycastHit _hitInfoRight;
            RaycastHit _hitInfoFront;
            RaycastHit _hitInfoBack;

            Vector3[] _normals = new Vector3[5];

            if (Physics.Raycast(_rayCenter, out _hitInfoCenter, groundAlignmentDistance, groundMask))
            {
                _normals[0] = _hitInfoCenter.normal;

                if (Physics.Raycast(_rayLeft, out _hitInfoLeft, groundAlignmentDistance, groundMask))
                {
                    _normals[1] = _hitInfoLeft.normal;
                }

                if (Physics.Raycast(_rayRight, out _hitInfoRight, groundAlignmentDistance, groundMask))
                {
                    _normals[2] = _hitInfoRight.normal;
                }

                if (Physics.Raycast(_rayFront, out _hitInfoFront, groundAlignmentDistance, groundMask))
                {
                    _normals[3] = _hitInfoFront.normal;
                }

                if (Physics.Raycast(_rayBack, out _hitInfoBack, groundAlignmentDistance, groundMask))
                {
                    _normals[4] = _hitInfoBack.normal;
                }

                Vector3 _allNormalsTogether = Vector3.zero;

                for (int i = 0; i < _normals.Length; i++)
                {
                    _allNormalsTogether += _normals[i];
                }

                return _allNormalsTogether / 5f;
            }

            return Vector3.zero;
        }

        public float GroundAngle()
        {
            Ray _rayCenter = new Ray(transform.position, -transform.up);
            Ray _rayLeft = new Ray(new Vector3(transform.position.x + groundAlignmentRaycastRadius, transform.position.y + groundAlignmentRayOffset, transform.position.z), -transform.up);
            Ray _rayRight = new Ray(new Vector3(transform.position.x - groundAlignmentRaycastRadius, transform.position.y + groundAlignmentRayOffset, transform.position.z), -transform.up);
            Ray _rayFront = new Ray(new Vector3(transform.position.x, transform.position.y + groundAlignmentRayOffset, transform.position.z + groundAlignmentRaycastRadius), -transform.up);
            Ray _rayBack = new Ray(new Vector3(transform.position.x, transform.position.y + groundAlignmentRayOffset, transform.position.z - groundAlignmentRaycastRadius), -transform.up);

            RaycastHit _hitInfoCenter;
            RaycastHit _hitInfoLeft;
            RaycastHit _hitInfoRight;
            RaycastHit _hitInfoFront;
            RaycastHit _hitInfoBack;

            float _allAnglesTogether = 0f;
            float _raycastLenght = groundAlignmentDistance;

            if (Physics.Raycast(_rayCenter, out _hitInfoCenter, _raycastLenght, groundMask))
            {
                float _angle = Vector3.Angle(_hitInfoCenter.normal, Vector3.up);

                _allAnglesTogether += _angle;
            }

            if (Physics.Raycast(_rayLeft, out _hitInfoLeft, _raycastLenght, groundMask))
            {
                Debug.DrawLine(_rayLeft.GetPoint(0), _hitInfoLeft.point, Color.green);
                float _angle = Vector3.Angle(_hitInfoLeft.normal, Vector3.up);

                _allAnglesTogether += _angle;
            }

            if (Physics.Raycast(_rayRight, out _hitInfoRight, _raycastLenght, groundMask))
            {
                Debug.DrawLine(_rayRight.GetPoint(0), _hitInfoRight.point, Color.green);
                float _angle = Vector3.Angle(_hitInfoRight.normal, Vector3.up);

                _allAnglesTogether += _angle;
            }

            if (Physics.Raycast(_rayFront, out _hitInfoFront, _raycastLenght, groundMask))
            {
                Debug.DrawLine(_rayFront.GetPoint(0), _hitInfoFront.point, Color.green);
                float _angle = Vector3.Angle(_hitInfoFront.normal, Vector3.up);

                _allAnglesTogether += _angle;
            }

            if (Physics.Raycast(_rayBack, out _hitInfoBack, _raycastLenght, groundMask))
            {
                Debug.DrawLine(_rayBack.GetPoint(0), _hitInfoBack.point, Color.green);
                float _angle = Vector3.Angle(_hitInfoBack.normal, Vector3.up);

                _allAnglesTogether += _angle;
            }

            float _averageAnle = _allAnglesTogether / 5f;

            return _averageAnle;
        }
    }
}