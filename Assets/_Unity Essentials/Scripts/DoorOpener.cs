using UnityEngine;

public class DoorOpener : MonoBehaviour
{
    private Animator doorAnimator;

    private void Awake()
    {
        doorAnimator = GetComponent<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Something entered the trigger: " + other.name);
        if (!other.CompareTag("Player")) return;

        if (doorAnimator != null) doorAnimator.SetTrigger("Door_Open");
    }
}
