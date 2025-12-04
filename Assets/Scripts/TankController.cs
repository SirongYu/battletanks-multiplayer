using UnityEngine;

public class TankController : MonoBehaviour
{

    public Rigidbody rb;
    public float speed = 25f;
    public float rotSpeed = 50f;
    public bool isGrounded = true;
    public Vector3 startPos = Vector3.zero;
    public Vector3 startRot = Vector3.zero;


    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startPos = transform.position;
        startRot = transform.localEulerAngles;
    }

    void FixedUpdate()
    {
        //for player controlling tank's movement and rotation
        float translation, rotation;

        translation = Input.GetAxis("Vertical") * speed * Time.fixedDeltaTime;
        rotation = Input.GetAxis("Horizontal") * rotSpeed * Time.fixedDeltaTime;

        Quaternion turn = Quaternion.Euler(0f, rotation, 0f);

        rb.MovePosition(rb.position + transform.forward * translation);
        rb.MoveRotation(rb.rotation * turn);

        //when tank drops, set tank to starting point
        if (transform.position.y < -3f)
        {
            transform.position = GameManager.Instance.createPos;
        }
    }

}
