

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Salto : MonoBehaviour
{
public float Speed;
public float JumpForce;
private Animator Animator;
private Rigidbody2D Rigidbody2D;
private float Horizontal;
private bool Grounded;

void Start()
{
   Rigidbody2D = GetComponent<Rigidbody2D>();
   Animator = GetComponent<Animator>();
}
// Update is called once per frame
void Update()
{
    Horizontal = Input.GetAxisRaw ("Horizontal");
    if (Physics2D.Raycast(transform.position, Vector3.down, 0.1f))
    Debug.DrawRay(transform.position,Vector3.down * 0.1f, Color.red);
    Animator.SetBool ("Salto", Horizontal !=0.0f);
    if (Horizontal != 0)
        {
        transform.localScale = new Vector3(Mathf.Sign(Horizontal), 1, 1);
        }

    if (Physics2D.Raycast(transform.position, Vector2.down, 1.5f))
        {
            Grounded = true;
        }
            else Grounded = false;

if (Input.GetKeyDown(KeyCode.W)&&Grounded==true)
    {
        Rigidbody2D.AddForce(Vector2.up * JumpForce);
    }
}

private void FixedUpdate()
  {
    Rigidbody2D.linearVelocity = new
Vector2(Horizontal, Rigidbody2D.linearVelocity.y);
  }
}


