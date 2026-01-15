using EnemyScripts.EnemyBaseScripts;
using Powers.TornadoPower;

namespace EnemyScripts.Enemies {
    public class SnakeEnemy : Enemy {
        private void Start() {
            Initialize();
            SetPower(GetComponent<TornadoPowerScript>());
        }
    }
}