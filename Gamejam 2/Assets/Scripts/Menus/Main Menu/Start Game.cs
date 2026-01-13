using UnityEngine;
using UnityEngine.SceneManagement;

namespace Menus.Main_Menu {
    public class StarGame : MonoBehaviour {

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start() {
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;
        }

        // Update is called once per frame
        void Update() { }

        public void OnClickStart() {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            SceneManager.LoadScene(1);
        }
    }
}