using UnityEngine;

public class BallController : MonoBehaviour
{
    public Rigidbody rb;
    public float speed = 15.0f;
    public int minSwipeRecognition = 500;
    public ParticleSystem wallParticle;

    private bool isTravelling;
    private Vector3 travelDirection;
    private Vector3 nextCollisionPosition;

    private Vector2 swipeStart;
    private Vector2 swipeEnd;
    private Vector2 currentSwipe;

    private Color solveColor;

    private void Start()
    {
        solveColor = Random.ColorHSV(0.5f, 1);
        GetComponent<MeshRenderer>().material.color = solveColor;
    }

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        HandleSwipeInput();
    }

    private void FixedUpdate()
    {
        if (isTravelling)
        {
            rb.velocity = travelDirection * speed;
        }

        Collider[] hitColliders = Physics.OverlapSphere(transform.position - (Vector3.up / 2), 0.15f);
        foreach (Collider hit in hitColliders)
        {
            GroundPiece ground = hit.GetComponent<GroundPiece>();
            if (ground && !ground.isColored)
            {
                ground.ChangeColor(solveColor);
            }
        }

        if (nextCollisionPosition != Vector3.zero &&
            Vector3.Distance(transform.position, nextCollisionPosition) < 1f)
        {
            isTravelling = false;
            rb.velocity = Vector3.zero;
            travelDirection = Vector3.zero;
            nextCollisionPosition = Vector3.zero;
        }
    }

    private void HandleSwipeInput()
    {
        if (isTravelling)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            swipeStart = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(0))
        {
            swipeEnd = Input.mousePosition;
            currentSwipe = swipeEnd - swipeStart;

            if (currentSwipe.sqrMagnitude < minSwipeRecognition)
                return;

            currentSwipe.Normalize();

            if (Mathf.Abs(currentSwipe.x) < 0.5f)
            {
                SetDestination(currentSwipe.y > 0 ? Vector3.forward : Vector3.back);
            }
            else if (Mathf.Abs(currentSwipe.y) < 0.5f)
            {
                SetDestination(currentSwipe.x > 0 ? Vector3.right : Vector3.left);
            }

            swipeStart = swipeEnd = currentSwipe = Vector2.zero;
        }
    }

    private void SetDestination(Vector3 direction)
    {
        travelDirection = direction;

        RaycastHit hit;
        if (Physics.Raycast(transform.position, direction, out hit, 100f))
        {
            nextCollisionPosition = hit.point;

            // ?? Play wall collision particle
            if (wallParticle != null)
            {
                wallParticle.transform.position = hit.point;
                wallParticle.Play();
                Debug.Log("Wall hit! Particle played.");
            }
        }
        else
        {
            nextCollisionPosition = transform.position + direction * 100f;
        }

        isTravelling = true;
    }
}
