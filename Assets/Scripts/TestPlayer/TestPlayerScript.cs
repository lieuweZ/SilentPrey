using UnityEngine;

public class TestMove : MonoBehaviour
{
    public float moveSpeed = 5f;
    public CharacterController controller;

    void Update()
    {
        // Get input from keyboard
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * moveSpeed * Time.deltaTime);
    }
}
