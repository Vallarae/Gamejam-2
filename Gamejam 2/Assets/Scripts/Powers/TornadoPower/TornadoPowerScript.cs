using System;
using Interfaces;
using UnityEngine;

//V was here :D
namespace Powers.TornadoPower {
    public class TornadoPowerScript : MonoBehaviour, IPower {

        private GameObject _tornado;
        
        public void OnUse(GameObject user) {
            if (ReferenceEquals(_tornado, null)) {
                _tornado = Resources.Load<GameObject>("PowerPrefabs/Tornado/Tornado");
                if (ReferenceEquals(_tornado, null)) return;
            }

            for (int i = 0; i < 8; i++) {
                TornadoObjectScript tornado = Instantiate(_tornado, user.transform.position, Quaternion.Euler(0, 45 * i, 0)).GetComponent<TornadoObjectScript>();
                
                tornado.gameObject.transform.localRotation = Quaternion.Euler(0, user.transform.rotation.y + 45 * i, 0);
                tornado.InitialiseOwner(user);
            }
        }
        public string name() {
            return "Tornado";
        }
        public float cooldown() {
            return 3f;
        }
        public string description() {
            return "Spawns 8 tornado's that shoot in all different directions";
        }
    }
}