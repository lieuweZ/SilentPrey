using UnityEngine;
using System.Collections.Generic;

namespace BossFight.Player
{
    public class ThrowTrajectoryVisualizer : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private CanThrower _canThrower;

        [Header("Trajectory Settings")]
        [SerializeField]
        [Tooltip("Number of dots to display along the trajectory")]
        private int _maxDots = 25;

        [SerializeField]
        private float _timeStep = 0.1f;

        [SerializeField]
        private float _maxTrajectoryTime = 5f;

        [Header("Visual Settings - Dotted Line")]
        [SerializeField]
        [Tooltip("Prefab for trajectory dots (REQUIRED - assign a sphere with material)")]
        private GameObject _trajectoryDotPrefab;

        [SerializeField]
        [Tooltip("Distance between dots")]
        private float _dotSpacing = 0.3f;

        [Header("Collision Detection")]
        [SerializeField]
        [Tooltip("Layers that the trajectory will collide with (e.g., Default, Weapons for walls)")]
        private LayerMask _collisionMask = ~0; // Default to everything

        private GameObject _dotsContainer;
        private List<GameObject> _trajectoryDots = new List<GameObject>();
        private bool _isAiming;
        private Vector3 _lastPredictedLandingPoint;
        private bool _hasValidLandingPoint;

        private const float GRAVITY = -9.81f;
        private const float CAN_DRAG = 0.1f;

        public bool IsAiming
        {
            get => _isAiming;
            set
            {
                _isAiming = value;
                UpdateDotsVisibility();
            }
        }

        public bool TryGetPredictedLandingPoint(out Vector3 landingPoint)
        {
            landingPoint = _lastPredictedLandingPoint;
            return _hasValidLandingPoint && _isAiming;
        }

        private void Awake()
        {
            if (_canThrower == null)
                _canThrower = GetComponent<CanThrower>();

            // Validate prefab is assigned
            if (_trajectoryDotPrefab == null)
            {
                Debug.LogError("ThrowTrajectoryVisualizer: Trajectory Dot Prefab is not assigned! Please assign a prefab in the Inspector.");
                enabled = false;
                return;
            }

            // Create container for dots
            CreateDotsContainer();

            // Create dot pool
            CreateDotPool();
        }

        private void CreateDotsContainer()
        {
            _dotsContainer = new GameObject("TrajectoryDots");
            _dotsContainer.transform.SetParent(transform);
            _dotsContainer.transform.localPosition = Vector3.zero;
            _dotsContainer.transform.localRotation = Quaternion.identity;
        }

        private void CreateDotPool()
        {
            for (int i = 0; i < _maxDots; i++)
            {
                // Instantiate the prefab
                GameObject dot = Instantiate(_trajectoryDotPrefab, _dotsContainer.transform);
                dot.name = $"TrajectoryDot_{i}";

                // Remove any colliders (we don't want dots to collide with anything)
                Collider[] colliders = dot.GetComponents<Collider>();
                foreach (Collider collider in colliders)
                {
                    Destroy(collider);
                }

                dot.SetActive(false);
                _trajectoryDots.Add(dot);
            }
        }

        private void OnDestroy()
        {
            // Clean up dots container (will also destroy all child dots)
            if (_dotsContainer != null)
                Destroy(_dotsContainer);

            _trajectoryDots.Clear();
        }

        public void UpdateTrajectory(Vector3 startPosition, Vector3 initialVelocity)
        {
            if (!_isAiming)
                return;

            Vector3[] points = CalculateTrajectoryPoints(startPosition, initialVelocity, out Vector3 landingPoint, out bool didHit);

            List<Vector3> dottedPoints = SamplePointsWithSpacing(points);

            // Update dot positions
            UpdateDotPositions(dottedPoints);

            _lastPredictedLandingPoint = landingPoint;
            _hasValidLandingPoint = didHit;
        }

        private List<Vector3> SamplePointsWithSpacing(Vector3[] points)
        {
            List<Vector3> sampledPoints = new List<Vector3>();

            if (points.Length == 0)
                return sampledPoints;

            float distanceTraveled = 0f;
            float nextDotDistance = 0f;

            sampledPoints.Add(points[0]);

            for (int i = 1; i < points.Length; i++)
            {
                float segmentLength = Vector3.Distance(points[i - 1], points[i]);
                distanceTraveled += segmentLength;

                if (distanceTraveled >= nextDotDistance)
                {
                    sampledPoints.Add(points[i]);
                    nextDotDistance = distanceTraveled + _dotSpacing;

                    if (sampledPoints.Count >= _maxDots)
                        break;
                }
            }

            return sampledPoints;
        }

        private void UpdateDotPositions(List<Vector3> points)
        {
            // Hide all dots first
            for (int i = 0; i < _trajectoryDots.Count; i++)
            {
                _trajectoryDots[i].SetActive(false);
            }

            // Position and show dots for trajectory points
            for (int i = 0; i < points.Count && i < _trajectoryDots.Count; i++)
            {
                _trajectoryDots[i].transform.position = points[i];
                _trajectoryDots[i].SetActive(_isAiming);
            }
        }

        private void UpdateDotsVisibility()
        {
            foreach (GameObject dot in _trajectoryDots)
            {
                dot.SetActive(_isAiming);
            }
        }

        private Vector3[] CalculateTrajectoryPoints(Vector3 startPosition, Vector3 initialVelocity, out Vector3 landingPoint, out bool didHit)
        {
            List<Vector3> points = new List<Vector3>();
            Vector3 currentPosition = startPosition;
            Vector3 currentVelocity = initialVelocity;

            landingPoint = startPosition;
            didHit = false;

            float timeElapsed = 0f;

            points.Add(currentPosition);

            while (timeElapsed < _maxTrajectoryTime)
            {
                currentVelocity = SimulateVelocityStep(currentVelocity, _timeStep);
                Vector3 nextPosition = currentPosition + currentVelocity * _timeStep;

                // Check for collision between current and next position
                Vector3 direction = nextPosition - currentPosition;
                float distance = direction.magnitude;

                if (distance > 0.001f)
                {
                    // Raycast to check for obstacles
                    if (Physics.Raycast(currentPosition, direction.normalized, out RaycastHit hit, distance, _collisionMask))
                    {
                        // Hit something! Stop trajectory here
                        landingPoint = hit.point;
                        didHit = true;
                        points.Add(hit.point);
                        break;
                    }
                }

                // No collision, continue trajectory
                currentPosition = nextPosition;
                points.Add(currentPosition);
                timeElapsed += _timeStep;

                if (points.Count > 500)
                    break;
            }

            return points.ToArray();
        }

        private Vector3 SimulateVelocityStep(Vector3 velocity, float deltaTime)
        {
            Vector3 gravityForce = Vector3.up * GRAVITY;
            velocity += gravityForce * deltaTime;

            velocity *= (1f - CAN_DRAG * deltaTime);

            return velocity;
        }

        public void HideTrajectory()
        {
            IsAiming = false;
            _hasValidLandingPoint = false;
        }

        public void ShowTrajectory()
        {
            IsAiming = true;
        }
    }
}