using Interfaces;
using UnityEditor;
using UnityEngine;

//V was here :D
namespace Powers.WavePower {
    public class WavePowerScript : MonoBehaviour, IPower {

        private GameObject _wave;
        
        public void OnUse(GameObject user) {
            if (ReferenceEquals(_wave, null)) {
                _wave = Resources.Load<GameObject>("PowerPrefabs/Wave/Wave");
                if (ReferenceEquals(_wave, null)) return;
            }
            
            WaveObjectScript waveScript = Instantiate(_wave, user.transform.position + transform.forward * 1.2f, user.transform.rotation).GetComponent<WaveObjectScript>();
            waveScript.InitialiseOwner(user);
        }
        public string name() {
            return "Wave";
        }
        public float cooldown() {
            return 3f;
        }
        public string description() {
            return "Spawns a wave that takes out as many enemies as possible";
        }
    }
}