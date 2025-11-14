using UnityEngine;

namespace Controller
{
    [RequireComponent(typeof(CreatureMover))]
    public class MovePlayerInput : MonoBehaviour
    {
        [Header("Input Settings")]
        [SerializeField]
        private KeyCode m_RunKey = KeyCode.LeftShift;

        private CreatureMover m_Mover;

        private void Awake()
        {
            m_Mover = GetComponent<CreatureMover>();
        }

        private void Update()
        {
            Vector2 moveInput = new Vector2(
                Input.GetAxisRaw("Horizontal"),
                Input.GetAxisRaw("Vertical")
            );

            bool jump = Input.GetButtonDown("Jump");
            bool run = Input.GetKey(m_RunKey);

            m_Mover.SetInput(moveInput, jump, run);
        }
    }
}