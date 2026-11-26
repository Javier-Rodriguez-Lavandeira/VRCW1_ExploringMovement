using UnityEngine;

public class GarageDoorOpen : MonoBehaviour
{
    [Header("Door Settings")]
    public Transform door;           
    public Vector3 closedPosition;    
    public Vector3 openPosition;      
    public float openSpeed = 20f;

    public AudioSource source;

    [Header("Control")]
    public bool openDoor = false;     

    private bool isMoving = false;

    private void Start()
    {
        source = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (!isMoving || door == null) return;

        Vector3 target = openDoor ? openPosition : closedPosition;
        float step = openSpeed * Time.deltaTime;

        door.localPosition = Vector3.MoveTowards(door.localPosition, target, step);

        if (Vector3.Distance(door.localPosition, target) < 0.001f)
        {
            source.Stop();
            door.localPosition = target;
            isMoving = false;
        }
    }

    public void OpenDoor()
    {
        if (door == null) return;
        source.Play();
        isMoving = true;
    }
}
