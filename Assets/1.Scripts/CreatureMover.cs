using UnityEngine;

namespace Controller
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(Animator))]
    [DisallowMultipleComponent]
    public class CreatureMover : MonoBehaviour
    {
        [SerializeField] private float m_WalkSpeed = 3.6f;
        [SerializeField] private float m_RunSpeed = 5.5f;
        [SerializeField, Range(0f, 720f)] private float m_RotateSpeed = 540f;
        [SerializeField] private float m_JumpForce = 5f;
        [SerializeField] private float m_Gravity = 15f;

        [SerializeField] private string m_VerticalParam = "Vert";
        [SerializeField] private string m_StateParam = "State";
        [SerializeField] private string m_JumpTrigger = "Jump";

        [SerializeField] private Transform m_CameraTransform;

        private Transform m_Transform;
        private CharacterController m_Controller;
        private Animator m_Animator;

        private Vector2 m_MoveInput;
        private bool m_JumpInput;
        private bool m_IsRunning;

        private Vector3 m_Velocity;
        private bool m_IsGrounded;

        private float m_CurrentSpeed;
        private float m_CurrentState;

        private void Awake()
        {
            m_Transform = transform;
            m_Controller = GetComponent<CharacterController>();
            m_Animator = GetComponent<Animator>();
        }

        private void Update()
        {
            CheckGrounded();
            HandleMovement();
            HandleJump();
            ApplyGravity();
            UpdateAnimator();
        }

        private void CheckGrounded()
        {
            m_IsGrounded = m_Controller.isGrounded;

            if (!m_IsGrounded)
            {
                Ray ray = new Ray(m_Transform.position + Vector3.up * 0.1f, Vector3.down);
                m_IsGrounded = Physics.Raycast(ray, 0.2f);
            }
        }

        private void HandleMovement()
        {
            if (m_MoveInput.sqrMagnitude < 0.01f)
                return;

            Vector3 forward = Vector3.forward;
            Vector3 right = Vector3.right;

            if (m_CameraTransform != null)
            {
                Vector3 cameraForward = m_CameraTransform.forward;
                cameraForward.y = 0f;

                if (cameraForward.sqrMagnitude > 0.01f)
                {
                    forward = cameraForward.normalized;
                    right = Vector3.Cross(Vector3.up, forward).normalized;
                }
            }

            Vector3 moveDir = (right * m_MoveInput.x + forward * m_MoveInput.y).normalized;

            if (moveDir.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDir);
                m_Transform.rotation = Quaternion.RotateTowards(
                    m_Transform.rotation,
                    targetRotation,
                    m_RotateSpeed * Time.deltaTime
                );

                float speed = m_IsRunning ? m_RunSpeed : m_WalkSpeed;
                m_Controller.Move(moveDir * speed * Time.deltaTime);
            }
        }

        private void HandleJump()
        {
            if (m_JumpInput && m_IsGrounded)
            {
                m_Velocity.y = m_JumpForce;

                foreach (var param in m_Animator.parameters)
                {
                    if (param.name == m_JumpTrigger && param.type == AnimatorControllerParameterType.Trigger)
                    {
                        m_Animator.SetTrigger(m_JumpTrigger);
                        break;
                    }
                }

                m_JumpInput = false;
            }
        }

        private void ApplyGravity()
        {
            if (m_IsGrounded && m_Velocity.y < 0f)
                m_Velocity.y = -2f;
            else
                m_Velocity.y -= m_Gravity * Time.deltaTime;

            m_Controller.Move(m_Velocity * Time.deltaTime);
        }

        private void UpdateAnimator()
        {
            float targetSpeed = m_MoveInput.sqrMagnitude > 0.01f ? 1f : 0f;
            m_CurrentSpeed = Mathf.Lerp(m_CurrentSpeed, targetSpeed, 10f * Time.deltaTime);
            m_Animator.SetFloat(m_VerticalParam, m_CurrentSpeed);

            float targetState = m_IsRunning ? 1f : 0f;
            m_CurrentState = Mathf.Lerp(m_CurrentState, targetState, 10f * Time.deltaTime);
            m_Animator.SetFloat(m_StateParam, m_CurrentState);
        }

        public void SetInput(Vector2 moveInput, bool jump, bool run)
        {
            m_MoveInput = Vector2.ClampMagnitude(moveInput, 1f);
            m_JumpInput = jump;
            m_IsRunning = run;
        }

        public void SetCameraTransform(Transform cameraTransform)
        {
            m_CameraTransform = cameraTransform;
        }
    }
}
