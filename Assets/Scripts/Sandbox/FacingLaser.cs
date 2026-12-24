using UnityEngine;

public class FacingLaser : MonoBehaviour
{
    [SerializeField] private float length = 10f;

    private void OnDrawGizmos()
    {
        Vector3 start = transform.position;
        Vector3 end = start + transform.forward * length;

        // Stop the laser at the first collider it hits
        if (Physics.Raycast(start, transform.forward, out RaycastHit hit, length))
            end = hit.point;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(start, end);
        Gizmos.DrawSphere(end, 0.1f);
    }
}