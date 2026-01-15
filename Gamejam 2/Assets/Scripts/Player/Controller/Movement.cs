using UnityEngine;
using UnityEngine.InputSystem;

//V was here :D
namespace Player.Controller {
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(PlayerInput))]
    public class Movement : MonoBehaviour {

        public float speed;
        public float jumpForce;
        public LayerMask groundLayer;
        
        private Rigidbody _rb;

        private Vector2 _moveInput;
        private bool _jumpButton;

        private bool _hasJumped;
        
        #region Unity Functions
        private void Start() {
            _rb =  GetComponent<Rigidbody>();
        }

        private void FixedUpdate() {
            Move(); Jump();
        }
        #endregion
        
        #region Input Methods

        public void OnMove(InputAction.CallbackContext cc) {
            _moveInput = cc.ReadValue<Vector2>();
        }

        public void OnJump(InputAction.CallbackContext cc) {
            _jumpButton = cc.performed;
            
            if (!cc.performed) _hasJumped = false;
        }
        
        #endregion
        
        #region Movement Methods

        private void Move() {
            Vector3 move = transform.forward * _moveInput.y + transform.right * _moveInput.x;
            move.Normalize();
            move *= speed;
            move.y = _rb.linearVelocity.y;

            _rb.linearVelocity = move;
        }

        private void Jump() {
            if (!(_jumpButton && isGrounded)) return;
            if (_hasJumped) return;
            
            _rb.AddForce(Vector3.up *  jumpForce, ForceMode.Impulse);
            _hasJumped = true;
        }
        
        #endregion
        
        #region Check Methods
        
        private bool isGrounded => Physics.Raycast(transform.position, Vector3.down, 1.1f, groundLayer);
        
        #endregion
    }
}