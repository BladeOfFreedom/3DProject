using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    //Player Movement
    private float move_speed = 10f;
    private Vector3 air_momentum = Vector3.zero;
    private Vector3 player_velocity_vector = Vector3.zero;
    private Vector3 player_move_vector = Vector3.zero;


    //Player State
    private bool on_ground = true;

    //References
    private Rigidbody rb;
    [SerializeField] private BoxCollider groundCheck;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        //groundCheck = GetComponentInChildren<BoxCollider>();
    }

    void Update()
    {
        
    }

    void FixedUpdate()
    {
        on_ground = Physics.CheckBox(groundCheck.bounds.center, groundCheck.bounds.extents, Quaternion.identity, LayerMask.GetMask("Ground"));

        if (on_ground)
        {
            Vector3 moveDir = (transform.forward * player_move_vector.z + transform.right * player_move_vector.x).normalized;
            player_velocity_vector = moveDir * move_speed;

            rb.linearVelocity = new Vector3(player_velocity_vector.x, rb.linearVelocity.y, player_velocity_vector.z);
        }
        else
        {
            rb.linearVelocity = new Vector3(air_momentum.x, rb.linearVelocity.y, air_momentum.z);
        }
        //Debug.Log(on_ground);
    }

    public void OnMove(InputAction.CallbackContext con)
    {
        if (con.performed || con.canceled)
        {
            Vector3 input = con.ReadValue<Vector3>();
            player_move_vector = new Vector3(input.x, 0, input.z);
        }
    }

    public void OnJump(InputAction.CallbackContext con)
    {
        if (con.performed && on_ground)
        {
            rb.AddForce(Vector3.up * 7f, ForceMode.Impulse);
            air_momentum = player_velocity_vector;
        }
    }


}
