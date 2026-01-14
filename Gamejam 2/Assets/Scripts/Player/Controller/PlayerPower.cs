using System.Collections.Generic;
using Interfaces;
using TMPro;
using UnityEngine;

namespace Player.Controller {
    public class PlayerPower : MonoBehaviour {

        public List<PowerUIObject> uiObjects;
        
        [SerializeField] private List<IPower> _powers;
        [SerializeField] private List<float> _cooldowns;

        private void Update() {
            int i;

            for (i = 0; i < _powers.Count; i++) {
                _cooldowns[i] += Time.deltaTime;
            }
            
            i = 0;
            foreach (PowerUIObject uiObject in uiObjects) {
                if (_powers[i] == null) {
                    i++;
                    continue;
                }
                
                uiObject.powerNameText.text = _powers[i].name;
                float remainingTime = _powers[i].cooldown - _cooldowns[i];
                int newRemainingTime = Mathf.RoundToInt(remainingTime);
                uiObject.powerCooldownText.text = remainingTime > 0 ? newRemainingTime.ToString() : "Ready!";
                
                i++;
            }
        }

        public void AddPower(IPower power) {
            if (_powers.Count == 4) return;
            
            _powers.Add(power);
        }
    }

    [System.Serializable]
    public struct PowerUIObject {
        public TMP_Text powerNameText;
        public TMP_Text powerCooldownText;
    }
}