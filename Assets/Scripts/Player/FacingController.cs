
using UnityEngine;

public class FacingController : MonoBehaviour
{
    [Header("References")]
    public Transform opponent;
    public Transform visualRoot;

    [Header("Facing Settings")]
    public float rotationSpeed = 720f;

    private void Update()
    {
        if (opponent == null || visualRoot == null)
            return;

        Vector3 direction = opponent.position - transform.position;

        direction.y = 0f;
        direction.z = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        float targetYRotation = direction.x > 0f ? 90f : -90f;

        Quaternion targetRotation =
            Quaternion.Euler(0f, targetYRotation, 0f);

        visualRoot.localRotation = Quaternion.RotateTowards(
            visualRoot.localRotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
}
