using UnityEngine;

public class Controller : MonoBehaviour
{
    public float moveSpeed = 1f;
    public float jumpSpeed = 5f;

    public Rigidbody player;

    

    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.A) == true)
        {
            player.AddForce(Vector3.left * moveSpeed);
        }

        if (Input.GetKey(KeyCode.D) == true)
        {
            player.AddForce(Vector3.right * moveSpeed);
        }

        if (Input.GetKey(KeyCode.W) == true)
        {
            player.AddForce(Vector3.forward * moveSpeed);
        }

        if (Input.GetKey(KeyCode.S) == true)
        {
            player.AddForce(Vector3.back * moveSpeed);

        }
            if (Input.GetKey(KeyCode.Space))
        {
            player.transform.Translate(new Vector3(0, jumpSpeed, 0));


        }
    }
}
