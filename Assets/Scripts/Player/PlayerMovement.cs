using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Values")]
    public float speed = 5f;
    public float rotationSpeed = 10f;
    public float rayDistance = 1f;

    [Header("Layer")]
    public LayerMask wallLayer;

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal") * -1;
        float vertical = Input.GetAxisRaw("Vertical") * -1;

        Vector3 movement = new Vector3(horizontal, 0f, vertical);

        if (movement.magnitude > 0.1f)
        {
            if (!Physics.Raycast(transform.position, movement.normalized, out RaycastHit hit, rayDistance, wallLayer))
            {
                transform.Translate(movement.normalized * speed * Time.deltaTime, Space.World);

                Quaternion toRotation = Quaternion.LookRotation(movement, Vector3.up);
                toRotation = Quaternion.Euler(0f, toRotation.eulerAngles.y, 0f);
                transform.rotation = Quaternion.Lerp(transform.rotation, toRotation, rotationSpeed * Time.deltaTime);
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, transform.forward * rayDistance);
    }
}