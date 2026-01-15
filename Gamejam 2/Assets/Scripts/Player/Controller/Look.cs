using UnityEngine;
using UnityEngine.InputSystem;

//V was here :D
namespace Player.Controller {
    public class Look : MonoBehaviour {
        public float sensitivity;
        public GameObject player;
        public GameObject cameraPivotPoint;
        public float cameraDistance = 3;

        private Vector2 _lookInput;
        private GameObject _camera;

        private float _xRotation;
        private float _yRotation;
        
        #region Unity Functions
        private void Start() {
            Cursor.lockState = CursorLockMode.Locked;
            _camera = Camera.main.gameObject;

            if (ReferenceEquals(_camera, null)) {
                Debug.Log("AHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHH");
            }
        }

        private void Update() {
            MoveCamera();
        }
        #endregion
        
        #region Input Methods

        public void OnLook(InputAction.CallbackContext cc) {
            _lookInput =  cc.ReadValue<Vector2>();
        }
        
        #endregion
        
        #region Look Methods

        private void MoveCamera() {
            float x = _lookInput.x * sensitivity * Time.deltaTime;
            float y = _lookInput.y * sensitivity * Time.deltaTime;

            _xRotation -= y;
            _yRotation += x;
            
            _xRotation = Mathf.Clamp(_xRotation, -90f, 90f);

            _camera.transform.rotation = Quaternion.Euler(_xRotation, _yRotation, 0);
            player.transform.rotation = Quaternion.Euler(0, _yRotation, 0);
            
            _camera.transform.position = cameraPivotPoint.transform.position - _camera.transform.forward * cameraDistance;
        }
        
        #endregion
    }
}