using UnityEngine;


    [System.Serializable]
    public class Sounds
    {
        public string name;
        public AudioClip Clip;
    [Range(0f, 10f)] public float volume = 1f;
}
