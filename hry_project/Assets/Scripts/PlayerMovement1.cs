using UnityEngine;

public class PlayerMovement1 : MonoBehaviour
{
    public Rigidbody2D body;
    [SerializeField] public float playerSpeed = 5; 
    public float originalSpeed = 5;
    public float originalMass = 1;

    private void Awake() {
        body = GetComponent<Rigidbody2D>();
    }

    private void Update() {
        float horInput = Input.GetAxis("Horizontal");

        body.velocity = new Vector2(horInput * playerSpeed, body.velocity.y);

        if(horInput < 0.01f)
        {
            transform.localScale = Vector3.one;
        } else if (horInput > 0.01f)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            body.velocity = new Vector2(body.velocity.x, playerSpeed);
        }

    }

}
