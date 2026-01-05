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
        private int _maxDots = 25;

        [SerializeField]
        private float _timeStep = 0.1f;

        [SerializeField]
        private float _maxTrajectoryTime = 5f;

        [Header("Visual Settings - Dotted Line")]
        [SerializeField]
        private float _dotSize = 0.1f;

        [SerializeField]
        private float _dotSpacing = 0.3f;

        [SerializeField]
        private Color _dotColor = Color.white;

        [Header("Collision Detection")]
        [SerializeField]
        [Tooltip("Layers that the trajectory will collide with (e.g., Default, Weapons for walls)")]
        private LayerMask _collisionMask = ~0; // Default to everything

        private GameObject _dotsContainer;
        private List<GameObject> _trajectoryDots = new List<GameObject>();
        private bool _isAiming;
        private Vector3 _lastPredictedLandingPoint;
        private bool _hasValidLandingPoint;

        // Physics simulation parameters (should match CanProjectile)
        private const float GRAVITY = -9.81f;
        private const float CAN_MASS = 0.5f;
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

        /// <summary>
        /// Gets the predicted landing point of the trajectory. Returns true if a valid landing point exists.
        /// </summary>
        public bool TryGetPredictedLandingPoint(out Vector3 landingPoint)
        {
            landingPoint = _lastPredictedLandingPoint;
            return _hasValidLandingPoint && _isAiming;
        }

        private void Awake()
        {
            // Auto-find CanThrower if not assigned
            if (_canThrower == null)
                _canThrower = GetComponent<CanThrower>();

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
                GameObject dot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                dot.transform.localScale = Vector3.one * _dotSize;
                dot.transform.SetParent(_dotsContainer.transform);

                // Remove collider from dots
                Collider collider = dot.GetComponent<Collider>();
                if (collider != null)
                    Destroy(collider);

                // Set white color
                Renderer renderer = dot.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material = new Material(Shader.Find("Unlit/Color"));
                    renderer.material.color = _dotColor;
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

            // Sample points with spacing for dotted effect
            List<Vector3> dottedPoints = SamplePointsWithSpacing(points);

            // Update dot positions
            UpdateDotPositions(dottedPoints);

            // Store landing point for public API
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

            sampledPoints.Add(points[0]); // Always add first point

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

            // Add starting point
            points.Add(currentPosition);

            while (timeElapsed < _maxTrajectoryTime)
            {
                // Simulate physics step
                currentVelocity = SimulateVelocityStep(currentVelocity, _timeStep);
                Vector3 nextPosition = currentPosition + currentVelocity * _timeStep;

                // Check for collision between current and next position
                Vector3 direction = nextPosition - currentPosition;
                float distance = direction.magnitude;

                if (distance > 0.001f)
                {
                    // Raycast to check for obstacles (including walls on Weapons layer)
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

                // Safety check: don't create infinite loops
                if (points.Count > 500)
                    break;
            }

            return points.ToArray();
        }

        private Vector3 SimulateVelocityStep(Vector3 velocity, float deltaTime)
        {
            // Apply gravity
            Vector3 gravityForce = Vector3.up * GRAVITY;
            velocity += gravityForce * deltaTime;

            // Apply drag (simplified air resistance)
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
