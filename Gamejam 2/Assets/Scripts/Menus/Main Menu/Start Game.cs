using UnityEngine;
using UnityEngine.SceneManagement;

//V was here :D
namespace Menus.Main_Menu {
    public class StarGame : MonoBehaviour {

        void Start() {
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;
        }

        public void OnClickStart() {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            SceneManager.LoadScene(1);
        }
    }
}