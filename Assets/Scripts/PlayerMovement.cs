using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    Rigidbody2D rigidbody2D;
    [SerializeField] float speed;
    Vector2 motionVector;

    void Awake() {
        rigidbody2D = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        motionVector = new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
    }
    private void FixedUpdate() {
        Move();
    }
    private void Move()
    {
        rigidbody2D.linearVelocity = motionVector * speed;
    }
    // Update is called once per frame
    
}
