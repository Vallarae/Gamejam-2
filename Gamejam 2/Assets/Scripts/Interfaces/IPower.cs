namespace Interfaces {
    public interface IPower {
        public void OnUse();
        public string name { get; set; }
        public string description { get; set; }
    }
}