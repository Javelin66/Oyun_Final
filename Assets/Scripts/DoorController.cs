using UnityEngine;

public class DoorController : MonoBehaviour
{
    public Vector3 openOffset = new Vector3(0, 4f, 0); // Kapý ne kadar yükselecek?
    private Vector3 closedPos;
    public float speed = 3f;
    private bool isOpen = false;

    void Start()
    {
        closedPos = transform.position;
    }

    void Update()
    {
        Vector3 target = isOpen ? closedPos + openOffset : closedPos;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
    }

    public void Open() { isOpen = true; }
    public void Close() { isOpen = false; }
}