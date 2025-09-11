using UnityEngine;

public class DoorController : MonoBehaviour
{
    [Header("Door Settings")]
    [SerializeField] Vector3 openOffset = new Vector3(0, 0, 3f);
    [SerializeField] float speed = 3f;

    Vector3 closedPosition;
    Vector3 openPosition;
    Vector3 targetPosition;

    void Start()
    {

        closedPosition = transform.position;
        openPosition = closedPosition + openOffset;
        targetPosition = closedPosition;

    }

    void Update()
    {

        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * speed);

    }

    public void OpenDoor()
    {
        targetPosition = openPosition;
    }

    public void CloseDoor()
    {
        targetPosition = closedPosition;
    }

}
