using System.Collections.Generic;
using Interfaces;
using Powers.BambooSpikePower;
using Powers.FireballPower;
using Powers.TornadoPower;
using Powers.WavePower;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

//V was here :D
namespace Player.Controller {
    public class PlayerPower : MonoBehaviour {

        public List<PowerUIObject> uiObjects;
        
        private IPower[] _powers;
        [SerializeField] private float[] _cooldowns;

        private void Start() {
            _powers = new IPower[4];
            _cooldowns = new float[4];
            
            BambooSpikePowerScript bambooScript = gameObject.AddComponent<BambooSpikePowerScript>();
            FireballPowerScript fireScript = gameObject.AddComponent<FireballPowerScript>();
            TornadoPowerScript tornadoScript = gameObject.AddComponent<TornadoPowerScript>();
            WavePowerScript waveScript = gameObject.AddComponent<WavePowerScript>();
            
            for (int i = 0; i < 4; i++) {
                _cooldowns[i] = 0f;
            }
            
            for (int i = 0; i < 4; i++) {
                _powers[i] = null;
            }
            
            AddPower(bambooScript);
            AddPower(fireScript);
            AddPower(tornadoScript);
            AddPower(waveScript);
        }
        
        private void Update() {
            int i;

            for (i = 0; i < _powers.Length; i++) {
                _cooldowns[i] += Time.deltaTime;
            }
            
            i = 0;
            foreach (PowerUIObject uiObject in uiObjects) {
                if (_powers[i] == null) {
                    i++;
                    continue;
                }
                
                uiObject.powerNameText.text = _powers[i].name();
                float remainingTime = _powers[i].cooldown() - _cooldowns[i];
                int newRemainingTime = Mathf.RoundToInt(remainingTime);
                uiObject.powerCooldownText.text = remainingTime > 0 ? newRemainingTime.ToString() : "Ready!";
                
                i++;
            }
        }
        
        #region Input Methods

        public void OnAbilityOne(InputAction.CallbackContext cc) {
            if (cc.started) ExecuteAbility(0);
        }
        
        public void OnAbilityTwo(InputAction.CallbackContext cc) {
            if (cc.started) ExecuteAbility(1);
        }
        
        public void OnAbilityThree(InputAction.CallbackContext cc) {
            if (cc.started) ExecuteAbility(2);
        }
        
        public void OnAbilityFour(InputAction.CallbackContext cc) {
            if (cc.started) ExecuteAbility(3);
        }
        
        #endregion

        public void AddPower(IPower power) {
            for (int i = 0; i < 4; i++) {
                if (_powers[i] == null) {
                    _powers[i] = power;
                    return;
                }
            }
        }

        private void ExecuteAbility(int index) {
            if (_powers[index] == null) return;
            if (_cooldowns[index] < _powers[index].cooldown()) return;
            
            _powers[index].OnUse(gameObject);
            _cooldowns[index] = 0f;
        }
    }

    [System.Serializable]
    public struct PowerUIObject {
        public TMP_Text powerNameText;
        public TMP_Text powerCooldownText;
    }
}