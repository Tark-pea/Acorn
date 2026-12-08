using UnityEngine;
public class FollowPlayer : MonoBehaviour
{
    public Transform player;
    public float speed = 150f, stopDist = 1.5f;
    CharacterVals cv;
    void Start() { cv = GetComponent<CharacterVals>(); }
    void Update()
    {
        if (cv.state != CharacterVals.State.Follower) return;
        if (Vector2.Distance(transform.position, player.position) > stopDist)
        {
            transform.position =
                Vector2.MoveTowards(transform.position, player.position, speed * 0.01f * Time.deltaTime * 60);
            gameObject.GetComponent<Collider2D>().isTrigger = true;
        }
    }
}
