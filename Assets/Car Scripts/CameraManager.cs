using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public GameObject Focus;
    public float distance = 5f;
    public float height = 2f;
    public float dampening = 1f;

    public float camOffsetX = 0f;  // replaces "l"
    public float camOffsetY = 1f;  // replaces "h2"
    public float camOffsetZ = 1f;  // replaces "d2"

    private int camMode = 0;
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            camMode = (camMode + 1) % 2; // Toggle between 0 and 1
        }

        if (camMode == 1)
        {
            // First-person or cockpit-style view
            transform.position = Focus.transform.position + Focus.transform.TransformDirection(new Vector3(camOffsetX, camOffsetY, camOffsetZ));
            transform.rotation = Focus.transform.rotation;
            cam.fieldOfView = 75f;
        }
        else
        {
            // Third-person follow view
            Vector3 desiredPosition = Focus.transform.position + Focus.transform.TransformDirection(new Vector3(0f, height, -distance));
            transform.position = Vector3.Lerp(transform.position, desiredPosition, dampening * Time.deltaTime);
            transform.LookAt(Focus.transform);
            cam.fieldOfView = 60f;
        }
    }
}
