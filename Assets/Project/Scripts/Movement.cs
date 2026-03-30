using UnityEngine;
using UnityEngine.Rendering;

public class Movement : MonoBehaviour
{
    public float leftPos = 4.5f;
    public float rightPos = -1.5f;
    public float centerPos = 1.5f;

    public int lineIndex = 0; // left = -1, center = 0, right = 1

    public Rigidbody rb;
    public float jumpForce = 7f;
    public bool isGrounded = true;

    public float speed = 10f;
    public GameObject ground;
    public GameObject playerCamera;

    private void Update()
    {
        InputCheck();
        LineChange();
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
        ground.transform.Translate(Vector3.forward * speed * Time.deltaTime);
        playerCamera.transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    public void InputCheck()
    {
        // left (A or leftArrow)
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            lineIndex--;
            lineIndex = Mathf.Clamp(lineIndex, -1, 1);
        }

        // right (D or rightArrow)
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            lineIndex++;
            lineIndex = Mathf.Clamp(lineIndex, -1, 1);
        }

        // Jump (W or Space or upArrow)
        if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space)) && isGrounded)
        {
            if (isGrounded == true) rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    public void LineChange()
    {
        if (lineIndex == -1)
        {
            transform.position = new Vector3(leftPos, transform.position.y, transform.position.z);
        }
        else if (lineIndex == 0)
        {
            transform.position = new Vector3(centerPos, transform.position.y, transform.position.z);
        }
        else if (lineIndex == 1)
        {
            transform.position = new Vector3(rightPos, transform.position.y, transform.position.z);
        }
    }
}
