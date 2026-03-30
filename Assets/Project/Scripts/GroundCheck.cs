using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    public Movement player;

    void OnTriggerEnter(Collider other)
    {
        player.isGrounded = true;
    }

    void OnTriggerExit(Collider other)
    {
        player.isGrounded = false;
    }
}
