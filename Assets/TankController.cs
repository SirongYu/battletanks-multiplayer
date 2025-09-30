using UnityEngine;

public class TankController : MonoBehaviour
{

    public Rigidbody rb;
    public float speed = 25f;
    public float rotSpeed = 50f;
    public bool isGrounded = true;

    void FixedUpdate()
    {
        float translation, rotation;

        translation = Input.GetAxis("Vertical") * speed * Time.fixedDeltaTime;
        //rotation = Input




    }






}
