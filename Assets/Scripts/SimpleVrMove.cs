using UnityEngine;

// Simple thumbstick movement for a Meta Quest Camera Rig.
// Left stick = move (in the direction you look). Right stick left/right = snap turn.
// Put this on [BuildingBlock] Camera Rig. It adds a CharacterController so you
// stand on the floor and can't walk through walls that have colliders.
[RequireComponent(typeof(CharacterController))]
public class SimpleVRMove : MonoBehaviour
{
    public float speed = 2f;        // walking speed in meters per second
    public float turnAngle = 45f;   // degrees per snap turn
    public float gravity = -9.81f;

    CharacterController cc;
    Transform head;
    float fallSpeed;
    bool turnReady = true;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        head = GetComponent<OVRCameraRig>().centerEyeAnchor;
    }

    void Update()
    {
        // Move with the left thumbstick
        Vector2 stick = OVRInput.Get(OVRInput.RawAxis2D.LThumbstick);
        Vector3 forward = head.forward; forward.y = 0f; forward.Normalize();
        Vector3 right = head.right; right.y = 0f; right.Normalize();
        Vector3 velocity = (forward * stick.y + right * stick.x) * speed;

        // Gravity so you stay on the floor
        if (cc.isGrounded) fallSpeed = -1f;
        else fallSpeed += gravity * Time.deltaTime;
        velocity.y = fallSpeed;

        cc.Move(velocity * Time.deltaTime);

        // Snap turn with the right thumbstick
        float turn = OVRInput.Get(OVRInput.RawAxis2D.RThumbstick).x;
        if (turnReady && Mathf.Abs(turn) > 0.7f)
        {
            transform.Rotate(0f, Mathf.Sign(turn) * turnAngle, 0f);
            turnReady = false;
        }
        else if (Mathf.Abs(turn) < 0.3f)
        {
            turnReady = true;
        }
    }
}