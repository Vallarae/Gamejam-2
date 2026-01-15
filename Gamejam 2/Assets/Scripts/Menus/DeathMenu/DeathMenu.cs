using UnityEngine;
using UnityEngine.SceneManagement;

namespace Menus.DeathMenu {
    public class DeathMenu : MonoBehaviour {
        public void ReturnToMainMenu() {
            SceneManager.LoadScene(0);
        }

        public void PlayAgain() {
            SceneManager.LoadScene(1);
        }

        public void QuitGame() {
            Application.Quit();
        }
    }
}