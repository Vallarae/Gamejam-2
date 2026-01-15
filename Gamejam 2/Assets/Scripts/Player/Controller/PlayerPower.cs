using System.Collections.Generic;
using System.Linq;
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

        private EXPBar _expBar;

        private BambooSpikePowerScript _bambooScript;
        private FireballPowerScript _fireScript;
        private TornadoPowerScript _tornadoScript;
        private WavePowerScript _waveScript;
        
        private void Start() {
            _powers = new IPower[4];
            _cooldowns = new float[4];
            
            _bambooScript = gameObject.AddComponent<BambooSpikePowerScript>();
            _fireScript = gameObject.AddComponent<FireballPowerScript>();
            _tornadoScript = gameObject.AddComponent<TornadoPowerScript>();
            _waveScript = gameObject.AddComponent<WavePowerScript>();
            
            _expBar = GetComponent<EXPBar>();
            
            for (int i = 0; i < 4; i++) {
                _cooldowns[i] = 0f;
            }
            
            for (int i = 0; i < 4; i++) {
                _powers[i] = null;
            }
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

                    uiObject.powerNameText.text = "";
                    uiObject.powerCooldownText.text = "";
                    
                    continue;
                }
                
                uiObject.powerNameText.text = _powers[i].name();
                float remainingTime = _powers[i].cooldown() - _cooldowns[i];
                int newRemainingTime = Mathf.RoundToInt(remainingTime);
                uiObject.powerCooldownText.text = remainingTime > 0 ? newRemainingTime.ToString() : "Ready!";
                
                i++;
            }

            if (_expBar.playerLvl == 10) {
                if (!_powers.Contains(_fireScript)) {
                    AddPower(_fireScript);
                }
            }

            if (_expBar.playerLvl == 17) {
                if (!_powers.Contains(_waveScript)) {
                    AddPower(_waveScript);
                }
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