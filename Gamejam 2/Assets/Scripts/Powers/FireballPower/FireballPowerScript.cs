using Interfaces;
using UnityEngine;

//V was here :D
namespace Powers.FireballPower {
    public class FireballPowerScript : MonoBehaviour, IPower {

        [SerializeField] private GameObject _fireBall;
        
        public void OnUse(GameObject user) {
            if (ReferenceEquals(_fireBall, null)) {
                _fireBall = Resources.Load<GameObject>("PowerPrefabs/Fireball/FireballObj");
                if (ReferenceEquals(_fireBall, null)) return;
            }
            
            Vector3 spawnOffset = user.transform.forward * 2;
            
            FireballObjectScript script = Instantiate(_fireBall, user.transform.position + spawnOffset, Quaternion.identity).GetComponent<FireballObjectScript>();
            script.InitialiseOwner(user);
        }
        
        public string name() { return "Fire Ball"; }
        
        public float cooldown() { return 3f; }
        
        public string description() { return "Shoots a ball of fire in the direction the player is looking"; }
    }
}