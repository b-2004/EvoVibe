using UnityEngine;
using UnityEngine.InputSystem;

public class OneDPMovement : MonoBehaviour
{
    public float speed = 10f;
    public Animator animator;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        animator = this.gameObject.GetComponent<Animator>();
        spriteRenderer = this.gameObject.GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        bool isMoving = false;

        if (Input.GetKey(KeyCode.A))
        {
            transform.position += new Vector3(-1, 0, 0) * speed * Time.deltaTime;
            animator.SetInteger("State", 1);
            isMoving = true;

            if (!spriteRenderer.flipX)
            {
                spriteRenderer.flipX = true; // Face left
            }
        }
        else if (Input.GetKey(KeyCode.D))
        {
            transform.position += new Vector3(1, 0, 0) * speed * Time.deltaTime;
            animator.SetInteger("State", 1);
            isMoving = true;

            if (spriteRenderer.flipX)
            {
                spriteRenderer.flipX = false; // Face right
            }
        }

        if (!isMoving)
        {
            animator.SetInteger("State", 0);
        }
    }
}
