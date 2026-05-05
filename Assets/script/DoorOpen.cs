using UnityEngine;

/// <summary>
/// Pure rotation helper for a door hinge.
/// Does NOT listen to input directly — controlled by DoorController.
/// Attach to the hinge (parent) object whose pivot is at the door's hinge.
/// </summary>
public class DoorOpen : MonoBehaviour
{
    [Tooltip("Degrees to rotate when door opens (Y axis)")]
    public float openAngle = 90f;

    [Tooltip("Rotation speed (higher = faster swing)")]
    public float speed = 2f;

    private bool      isOpen;
    private Quaternion closedRot;
    private Quaternion openRot;

    void Start()
    {
        closedRot = transform.rotation;
        openRot   = Quaternion.Euler(0, openAngle, 0) * closedRot;
    }

    void Update()
    {
        Quaternion target = isOpen ? openRot : closedRot;
        transform.rotation = Quaternion.Lerp(transform.rotation, target, Time.deltaTime * speed);
    }

    /// <summary>Call from DoorController to open.</summary>
    public void OpenDoor()  => isOpen = true;

    /// <summary>Call from DoorController to close.</summary>
    public void CloseDoor() => isOpen = false;
}
