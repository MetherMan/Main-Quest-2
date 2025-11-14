using UnityEngine;

namespace Controller
{
    public class ThirdPersonCamera : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField]
        private Transform m_Target; 

        [Header("Camera Settings")]
        [SerializeField]
        private float m_Distance = 5f;
        [SerializeField]
        private float m_HeightOffset = 1.5f;
        [SerializeField, Range(0f, 360f)]
        private float m_RotationSpeed = 180f;
        [SerializeField]
        private float m_MinVerticalAngle = -20f;
        [SerializeField]
        private float m_MaxVerticalAngle = 60f;
        [SerializeField]
        private float m_ZoomSpeed = 2f;
        [SerializeField]
        private float m_SmoothSpeed = 10f;

        [Header("Mouse Settings")]
        [SerializeField]
        private float m_MouseSensitivity = 3f;
        private Transform m_Transform;
        private float m_CurrentX = 0f;
        private float m_CurrentY = 20f;
        public Transform CameraTransform => m_Transform;
        private void Awake()
        {
            m_Transform = transform;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void LateUpdate()
        {
            if (m_Target == null) return;
            HandleInput();
            UpdateCameraPosition();
        }

        private void HandleInput()
        {
            float mouseX = Input.GetAxis("Mouse X") * m_MouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * m_MouseSensitivity;
            m_CurrentX += mouseX;
            m_CurrentY -= mouseY; 
            m_CurrentY = Mathf.Clamp(m_CurrentY, m_MinVerticalAngle, m_MaxVerticalAngle);
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            m_Distance = Mathf.Clamp(m_Distance - scroll * m_ZoomSpeed, 2f, 10f);
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (Cursor.lockState == CursorLockMode.Locked)
                {
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                }
                else
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                }
            }
        }

        private void UpdateCameraPosition()
        {
            Vector3 targetPosition = m_Target.position + Vector3.up * m_HeightOffset;
            Quaternion rotation = Quaternion.Euler(m_CurrentY, m_CurrentX, 0f);
            Vector3 negDistance = new Vector3(0f, 0f, -m_Distance);
            Vector3 desiredPosition = targetPosition + rotation * negDistance;
            RaycastHit hit;
            Vector3 direction = desiredPosition - targetPosition;
            if (Physics.Raycast(targetPosition, direction.normalized, out hit, direction.magnitude))
            {
                desiredPosition = hit.point - direction.normalized * 0.2f;
            }
            m_Transform.position = Vector3.Lerp(m_Transform.position, desiredPosition, m_SmoothSpeed * Time.deltaTime);
            m_Transform.LookAt(targetPosition);
        }
    }
}