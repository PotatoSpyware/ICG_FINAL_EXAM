using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] Rigidbody2D rb;
    [SerializeField] float speed = 5;
    [SerializeField] Transform cam;
    Vector2 dir;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        dir = Vector2.zero;
        if (Input.GetKey(KeyCode.W))
        {
            dir.y += 1;
            Debug.Log("Why");
        }
        if (Input.GetKey(KeyCode.S))
        {
            dir.y -= 1;
        }
        if (Input.GetKey(KeyCode.A))
        {
            dir.x -= 1;
        }
        if (Input.GetKey(KeyCode.D))
        {
            dir.x += 1;
        }
        dir.Normalize();
        rb.linearVelocity = dir * speed;
        cam.SetPositionAndRotation(new Vector3(cam.position.x, this.transform.position.y, cam.position.z), cam.rotation);
    }
}
