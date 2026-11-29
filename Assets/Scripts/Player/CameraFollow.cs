using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float zoomSpeed = 1f, minSize = 3f, maxSize = 12f;
    
    private Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        transform.position = new Vector3(target.position.x, target.position.y, -10f);
        float size = cam.orthographicSize - Input.mouseScrollDelta.y * zoomSpeed;
        size = Mathf.Clamp(size, minSize, maxSize);
        cam.orthographicSize = size;
    }
}
