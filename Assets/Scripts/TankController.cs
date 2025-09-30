using UnityEngine;

public class TankController : MonoBehaviour
{

    public Rigidbody rb;
    public float speed = 25f;
    public float rotSpeed = 50f;
    public bool isGrounded = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {

        float translation, rotation;

        translation = Input.GetAxis("Vertical") * speed * Time.fixedDeltaTime;
        rotation = Input.GetAxis("Horizontal") * rotSpeed * Time.fixedDeltaTime;

        Quaternion turn = Quaternion.Euler(0f, rotation, 0f);

        rb.MovePosition(rb.position + transform.forward * translation);
        rb.MoveRotation(rb.rotation * turn);
        
    }

}
