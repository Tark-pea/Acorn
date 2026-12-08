using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D bodyPlayer;
    public float walkingSpeed = 850;
    public float runningSpeed = 1125;

    private float horizontal;
    private float vertical;
    private float _speed;

    private Vector3 movement;

    // Start is called before the first frame update
    void Start()
    {
        bodyPlayer = GetComponent<Rigidbody2D>();

    }

    // Update is called once per frame
    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
        vertical = Input.GetAxisRaw("Vertical");

        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.Joystick1Button1))
        {
            _speed = runningSpeed;
        }
        else
        {
            _speed = walkingSpeed;
        }

    }

    private void FixedUpdate()
    {
        movement = new Vector3(horizontal, vertical, 0).normalized;
        bodyPlayer.linearVelocity = new Vector3(movement.x * _speed, movement.y * _speed, movement.z * _speed) * Time.fixedDeltaTime;

        

        Debug.Log(bodyPlayer.linearVelocity);
        Debug.Log(movement);

    }
}
