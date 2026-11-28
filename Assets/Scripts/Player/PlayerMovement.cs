using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    private CharacterController controller;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    public void Move(Vector3 moveDirection)
    {
        Vector3 moveVector = moveSpeed * Time.deltaTime * new Vector3(moveDirection.x, 0, moveDirection.y);

        Vector3 movement = transform.TransformDirection(moveVector);

        controller.Move(movement);
    }
}
