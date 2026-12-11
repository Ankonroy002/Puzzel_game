using UnityEngine;

public class Player : MonoBehaviour
{
    // Movement Variables
    public float x, z, speed = 350f;

    // Size Variables
    public float scaleSpeed = 20f;
    public float minSize = 5f;
    public float maxSize = 60f;

    // Point & Score Variables
    public int score = 0;
    public float pointRotateSpeed = 120f;

    // Camera Variables
    public Vector3 cameraPosition = new Vector3(488.5f, 860f, 120f);
    public Vector3 cameraRotation = new Vector3(72f, 0f, 0f);

    private Rigidbody rb;
    private Vector3 movement;
    private GameObject pointObject;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (speed <= 100f)
        {
            speed = 350f;
        }

        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        // Make object-1 and objetc-2 pushable obstacles
        SetupObstacle("object-1");
        SetupObstacle("objetc-2");

        // Setup spinning point trigger
        pointObject = GameObject.Find("point");
        if (pointObject != null)
        {
            Collider pointCol = pointObject.GetComponent<Collider>();
            if (pointCol != null)
            {
                pointCol.isTrigger = true;
            }
        }

        // Position camera to show the full game arena
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = cameraPosition;
            cam.transform.eulerAngles = cameraRotation;
            cam.farClipPlane = 2500f;
        }
    }

    void Update()
    {
        // Movement Input
        x = Input.GetAxis("Horizontal");
        z = Input.GetAxis("Vertical");
        movement = new Vector3(x, 0, z).normalized;

        // Make Ball Bigger (E)
        if (Input.GetKey(KeyCode.E))
        {
            ChangeSize(1);
        }

        // Make Ball Smaller (Q)
        if (Input.GetKey(KeyCode.Q))
        {
            ChangeSize(-1);
        }

        // Rotate point in place
        if (pointObject != null)
        {
            pointObject.transform.Rotate(0f, pointRotateSpeed * Time.deltaTime, 0f, Space.World);
        }
    }

    void FixedUpdate()
    {
        // Velocity movement keeps collision with walls
        rb.linearVelocity = new Vector3(movement.x * speed, rb.linearVelocity.y, movement.z * speed);
    }

    void ChangeSize(int direction)
    {
        float currentSize = transform.localScale.x;
        float newSize = currentSize + direction * scaleSpeed * Time.deltaTime;
        newSize = Mathf.Clamp(newSize, minSize, maxSize);

        // If growing, check that new size will not clip through walls
        if (newSize > currentSize)
        {
            float sizeDiff = newSize - currentSize;
            Vector3 newPos = transform.position + Vector3.up * (sizeDiff * 0.5f);
            float newRadius = newSize * 0.5f;

            Collider[] hits = Physics.OverlapSphere(newPos, newRadius - 0.5f);
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i].gameObject != gameObject && !hits[i].isTrigger)
                {
                    return;
                }
            }

            transform.position = newPos;
        }

        transform.localScale = Vector3.one * newSize;
    }

    void SetupObstacle(string obstacleName)
    {
        GameObject obj = GameObject.Find(obstacleName);
        if (obj != null && obj.GetComponent<Rigidbody>() == null)
        {
            Rigidbody objRb = obj.AddComponent<Rigidbody>();
            objRb.mass = 0.5f;
            objRb.linearDamping = 4f;
            objRb.freezeRotation = true;
            objRb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == pointObject)
        {
            score += 1;
            Destroy(pointObject);
            pointObject = null;
        }
    }

    void OnGUI()
    {
        GUI.skin.label.fontSize = 24;
        GUI.Label(new Rect(20, 20, 300, 40), "Points: " + score);

        if (pointObject == null && score > 0)
        {
            GUI.Label(new Rect(20, 60, 300, 40), "You Win!");
        }
    }
}
