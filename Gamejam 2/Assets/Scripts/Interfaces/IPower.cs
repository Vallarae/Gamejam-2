using UnityEngine;

//V was here :D
namespace Interfaces {
    public interface IPower {
        public void OnUse(GameObject user);
        public string name();
        public float cooldown();
        public string description();
    }
}
