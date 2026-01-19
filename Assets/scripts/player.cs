using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float jumpSpeed = 12f;
    [SerializeField] bool isGrounded = false;
    [SerializeField] bool isDead = false;
    Vector2 moveInput;
    Rigidbody2D _rb;
    Animator _anim;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _anim = GetComponent<Animator>();
    }
    void Update()
    {
        if (isDead)
        {
            _rb.linearVelocity = Vector2.zero;
            return;
        }
        Run();
        FlipSprite();
    }
    IEnumerator HandleDeath()
    {
        isDead = true;
        _anim.SetBool("isDead", true);
        _rb.bodyType = RigidbodyType2D.Static;
        yield return new WaitForSeconds(2f);
        RestartLevel();
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Cave")) isGrounded = true;
        else if (other.gameObject.CompareTag("Enemy") && !isDead)
        {
            StartCoroutine(HandleDeath());
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Cave")) isGrounded = false;
    }
    void RestartLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }
    void OnMove(InputValue value)
    {
        if (isDead) return;
        moveInput = value.Get<Vector2>();
    }
    void OnJump(InputValue value)
    {
        if (isDead) return;
        if (value.isPressed && isGrounded) _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpSpeed);
    }
    void Run()
    {
        Vector2 playerVelocity = new Vector2(moveInput.x * moveSpeed, _rb.linearVelocity.y);
        _rb.linearVelocity = playerVelocity;
        bool hasHorizontalSpeed = Mathf.Abs(_rb.linearVelocity.x) > Mathf.Epsilon;
        _anim.SetBool("isRunning", hasHorizontalSpeed);
    }
    void FlipSprite()
    {
        bool hasHorizontalSpeed = Mathf.Abs(_rb.linearVelocity.x) > Mathf.Epsilon;
        if (hasHorizontalSpeed) transform.localScale = new Vector2((Mathf.Sign(_rb.linearVelocity.x) * 5f), 5f);
    }
}