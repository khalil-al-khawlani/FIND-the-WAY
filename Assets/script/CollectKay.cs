using System.Collections;
using UnityEngine;

/// <summary>
/// Attach to the Player in Scene 00.
/// Left-click while looking at a "Key" tagged object to collect it.
/// Stops the timer, then loads the Scoreboard scene.
/// </summary>
public class CollectKay : MonoBehaviour
{
    [Header("Detection Settings")]


 
        [SerializeField] private float rayDistance = 5f;

        void Update()
        {
            // ray from mouse center (tutorial uses screen mouse)
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (!Physics.Raycast(ray, out hit, rayDistance)) return;

            // left click: collect key
            if (Input.GetMouseButtonDown(0))
            {
                if (hit.transform.CompareTag("Key"))
                {
                    Destroy(hit.transform.gameObject);
                    Debug.Log("Key picked up");
                }
            }

            // press E: open door if looking at it
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (hit.transform.CompareTag("Door"))
                {
                    var anim = hit.transform.GetComponentInChildren<Animator>();
                    if (anim != null)
                    {
                        anim.SetTrigger("OpenDoor");
                        Debug.Log("Door animator triggered: OpenDoor");
                        return;
                    }

                    var hinge = hit.transform.GetComponentInChildren<DoorOpen>();
                    if (hinge != null)
                    {
                        hinge.OpenDoor();
                        Debug.Log("DoorOpen.OpenDoor called");
                        return;
                    }

                    Debug.Log("No door handler found on hit object.");
                }
            }
        }
    }
        
