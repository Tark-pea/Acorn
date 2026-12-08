using UnityEngine;

public class HurtMan : MonoBehaviour
{
        public float liftProgress;
        public float liftNeeded = 6f;
        public bool freed;
        public Collider2D painZone;
        public CharacterVals asFollower;

        void Start()
        {
                asFollower = GetComponent<CharacterVals>();
        }
}
