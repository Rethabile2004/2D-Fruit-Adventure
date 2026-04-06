using UnityEngine;

// RE Siase Student Number: 222052986
// Game Mechanic: Smooth camera that follows the player
public class CameraFollow : MonoBehaviour
{
    public Transform player;              // drag Player in Inspector
    public float smoothSpeed = 5f;
    public Vector2 offset = new(0f, 1f); // slightly above player

    private void LateUpdate()
    {
        // calculate target position (keep camera Z fixed)
        Vector3 target = new(
            player.position.x + offset.x,
            player.position.y + offset.y,
            transform.position.z
        );

        // smoothly move camera towards target
        transform.position = Vector3.Lerp(
            transform.position,
            target,
            smoothSpeed * Time.deltaTime
        );
    }
}