using Interfaces;
using UnityEngine;

//V was here :D
namespace Powers.BambooSpikePower {
    public class BambooSpikePowerScript : MonoBehaviour, IPower {

        public GameObject bamboo;
        
        public void OnUse(GameObject user) {
            if (ReferenceEquals(bamboo, null)) {
                bamboo = Resources.Load<GameObject>("PowerPrefabs/BambooSpike/Spike");
                if (ReferenceEquals(bamboo, null)) return;
            }
            
            Vector3 spawnCenter = user.transform.position + user.transform.forward * 7;

            for (int i = 0; i < 5; i++) {
                Vector3 offset = new Vector3(
                    Random.Range(-5, 5),
                    0,
                    Random.Range(-5, 5)
                );
                
                Vector3 spawnPosition = spawnCenter + offset;
                
                BambooSpikeObjectScript bambooScript = Instantiate(bamboo, spawnPosition, Quaternion.identity).GetComponent<BambooSpikeObjectScript>();
                bambooScript.SetOwner(user);
            }
        }

        public string name() { return "Bamboo Spikes"; }
        public float cooldown() { return 3f; }
        
        public string description() { return "Spawns Bamboo Spikes to strike nearby opponents"; }
    }
}