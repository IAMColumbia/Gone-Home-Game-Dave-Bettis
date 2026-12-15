using JetBrains.Annotations;
using UnityEngine;

public class DoorAnimationController : MonoBehaviour
{
    public Transform door;
    public float openHeight = 4f;
    public float speed = 2f;

    private Vector3 closedPosition;
    private Vector3 openPosition;
    private bool isOpen = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        closedPosition = door.position;
        openPosition = door.position + Vector3.up * openHeight;
    }

    // Update is called once per frame
    void Update()
    {
        if (door == null) return;
        {
            Vector3 target = isOpen ? openPosition : closedPosition;
            door.position = Vector3.MoveTowards(door.position, target, speed * Time.deltaTime);
        }

         
    }

    public void ToggleDoor()
    {
        isOpen = !isOpen;

        AudioSource doorAudio = GetComponent<AudioSource>();
        if (doorAudio != null)
        {
            doorAudio.Play();
        }
        Debug.Log("Door toggled: " + isOpen);
    }
}
