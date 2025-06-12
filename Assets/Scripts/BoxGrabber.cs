using UnityEngine;
using UnityEngine.InputSystem;

public class BoxGrabber : MonoBehaviour
{
    private Camera cam;
    private GameObject grabbedBox;
    private Vector3 grabOffset;
    private float currentGrabDistance;

    public float maxGrabDistance = 20f;
    public LayerMask boxLayer;
    public float destroyDelay = 1f;

    private PlayerInputActions inputActions;
    private Vector2 cursorPosition;
    private bool isClicking = false;

    public BoxSpawnerAdd spawnerAdd;

    public DropZoneTrigger dropZone;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        if (inputActions == null)
            inputActions = new PlayerInputActions();

        inputActions.Gameplay.Enable();

        inputActions.Gameplay.Position.performed += ctx =>
        {
            cursorPosition = ctx.ReadValue<Vector2>();
        };

        inputActions.Gameplay.Click.started += _ => isClicking = true;
        inputActions.Gameplay.Click.canceled += _ => isClicking = false;
    }

    private void OnDisable()
    {
        if (inputActions != null)
        {
            inputActions.Gameplay.Disable();
        }
    }

    private void Start()
    {
        cam = Camera.main;
    }

    private void Update()
    {
        if (dropZone == null)
        {
            Debug.LogWarning("dropZone не назначен в инспекторе!");
        }

        if (isClicking && grabbedBox == null)
        {
            Ray ray = cam.ScreenPointToRay(cursorPosition);
            if (Physics.Raycast(ray, out RaycastHit hit, maxGrabDistance, boxLayer))
            {
                grabbedBox = hit.collider.gameObject;
                grabbedBox.GetComponent<Rigidbody>().isKinematic = true;

                grabOffset = grabbedBox.transform.position - hit.point;
                currentGrabDistance = Vector3.Distance(cam.transform.position, hit.point);
            }
        }

        if (isClicking && grabbedBox != null)
        {
            Ray ray = cam.ScreenPointToRay(cursorPosition);
            Vector3 targetPoint = ray.GetPoint(currentGrabDistance);
            grabbedBox.transform.position = targetPoint + grabOffset;
        }

        if (!isClicking && grabbedBox != null)
        {
            Rigidbody boxRigidbody = grabbedBox.GetComponent<Rigidbody>();

            if (dropZone.boxIsInside)
            {
                spawnerAdd.SpawnBox();
                Destroy(grabbedBox);
            }
            else
            {
                boxRigidbody.isKinematic = false;
                StartCoroutine(DestroyBoxWithDelay(grabbedBox, destroyDelay));
            }

            grabbedBox = null;
        }
    }

    private System.Collections.IEnumerator DestroyBoxWithDelay(GameObject box, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (box != null)
        {
            Destroy(box);
        }
    }
}