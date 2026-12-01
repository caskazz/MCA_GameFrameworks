using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(Rigidbody))]
public class Customer : MonoBehaviour
{
    private enum State { Browsing, Approaching, Waiting, Leaving }

    public enum DeliveryResult { NotWaiting, WrongPainting, Accepted }

    [SerializeField] private float speed = 2.5f;
    [SerializeField] private float arriveDistance = 0.3f;
    [SerializeField] private Vector2 browseDurationRange = new Vector2(15f, 40f);
    [SerializeField] private Vector2 lookTimeRange = new Vector2(2f, 5f);
    [Range(0f, 1f)]
    [SerializeField] private float buyChance = 0.6f;
    [SerializeField] private float stopDistance = 1.5f;
    [SerializeField] private float patience = 40f;
    [SerializeField] private int energyCost = 2;
    [SerializeField] private float retryApproachDelay = 3f;
    [SerializeField] private Vector3 speechOffset = new Vector3(0f, 2.3f, 0f);
    [SerializeField] private float maxLeaveTime = 30f;

    private Rigidbody rb;
    private GameUI gameUI;
    private EnergySystem playerEnergy;
    private Label speechBubble;
    private string currentSpeech = "";

    private Transform target;
    private Transform[] patrolPoints;
    private Transform exitPoint;

    private State state = State.Browsing;
    private bool wantsToBuy;
    private float browseEndTime;
    private int currentPoint = -1;
    private bool isLooking;
    private float lookUntil;
    private string requestedPainting;
    private float waitStartTime;
    private float leaveStartTime;

    // Only one customer at a time walks up to the player.
    private static Customer currentBuyer;

    // Customers standing next to the player, waiting for their painting.
    private static readonly List<Customer> waitingCustomers = new List<Customer>();

    public event System.Action<Customer> Despawned;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // Stop physics from tipping the customer over.
        rb.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    // Called by the spawner right after the customer is created.
    public void Initialize(Transform player, Transform[] browsePoints, Transform exit)
    {
        target = player;
        patrolPoints = browsePoints;
        exitPoint = exit;
    }

    void Start()
    {
        gameUI = FindAnyObjectByType<GameUI>();
        playerEnergy = FindAnyObjectByType<EnergySystem>();

        if (gameUI != null)
            speechBubble = gameUI.CreateSpeechBubble();

        IgnoreOtherCustomers();

        wantsToBuy = Random.value <= buyChance;
        browseEndTime = Time.time + Random.Range(browseDurationRange.x, browseDurationRange.y);
    }

    // Customers walk through each other, so they can never block one another.
    void IgnoreOtherCustomers()
    {
        Collider[] mine = GetComponentsInChildren<Collider>();

        foreach (Customer other in FindObjectsByType<Customer>(FindObjectsSortMode.None))
        {
            if (other == this) continue;

            foreach (Collider theirs in other.GetComponentsInChildren<Collider>())
            {
                foreach (Collider collider in mine)
                    Physics.IgnoreCollision(collider, theirs);
            }
        }
    }

    void OnDestroy()
    {
        waitingCustomers.Remove(this);

        if (currentBuyer == this)
            currentBuyer = null;

        if (gameUI != null)
            gameUI.RemoveSpeechBubble(speechBubble);
    }

    void FixedUpdate()
    {
        switch (state)
        {
            case State.Browsing: UpdateBrowsing(); break;
            case State.Approaching: UpdateApproaching(); break;
            case State.Waiting: UpdateWaiting(); break;
            case State.Leaving: UpdateLeaving(); break;
        }
    }

    void LateUpdate()
    {
        // Keep the speech bubble on screen above the customer's head.
        if (gameUI != null && speechBubble != null)
            gameUI.UpdateSpeechBubble(speechBubble, transform.position + speechOffset, currentSpeech);
    }

    // ---------- Browsing ----------

    void UpdateBrowsing()
    {
        if (Time.time >= browseEndTime)
        {
            if (!wantsToBuy)
            {
                StartLeaving();
                return;
            }

            if (TryStartApproach()) return;
            browseEndTime = Time.time + retryApproachDelay;
        }

        if (patrolPoints == null || patrolPoints.Length == 0)
        {
            Stop();
            return;
        }

        // Stand in front of the painting for a while, facing it.
        if (isLooking)
        {
            if (Time.time < lookUntil)
            {
                Stop();
                FaceDirection(patrolPoints[currentPoint].forward);
                return;
            }

            isLooking = false;
            currentPoint = PickNextPoint();
        }

        if (currentPoint < 0)
            currentPoint = PickNextPoint();

        Vector3 destination = patrolPoints[currentPoint].position;
        MoveToward(destination);

        if (FlatDistance(rb.position, destination) <= arriveDistance)
        {
            isLooking = true;
            lookUntil = Time.time + Random.Range(lookTimeRange.x, lookTimeRange.y);
        }
    }

    int PickNextPoint()
    {
        if (patrolPoints.Length == 1) return 0;

        int next;
        do
        {
            next = Random.Range(0, patrolPoints.Length);
        } while (next == currentPoint);

        return next;
    }

    // ---------- Buying ----------

    // Returns false if another customer is being served, so we try again later.
    bool TryStartApproach()
    {
        if (target == null)
        {
            StartLeaving();
            return true;
        }

        if (currentBuyer != null && currentBuyer != this)
            return false;

        requestedPainting = PickRandomPaintingName();
        if (requestedPainting == null)
        {
            StartLeaving();
            return true;
        }

        currentBuyer = this;
        state = State.Approaching;
        return true;
    }

    string PickRandomPaintingName()
    {
        PaintingItem[] paintings = FindObjectsByType<PaintingItem>(FindObjectsSortMode.None);
        return paintings.Length == 0 ? null : paintings[Random.Range(0, paintings.Length)].PaintingName;
    }

    void UpdateApproaching()
    {
        if (target == null)
        {
            StartLeaving();
            return;
        }

        if (FlatDistance(rb.position, target.position) <= stopDistance)
        {
            Stop();
            state = State.Waiting;
            waitingCustomers.Add(this);
            waitStartTime = Time.time;
            currentSpeech = "I want the painting \"" + requestedPainting + "\"!";
            return;
        }

        MoveToward(target.position);
    }

    void UpdateWaiting()
    {
        Stop();
        FaceDirection(target.position - rb.position);

        if (Time.time - waitStartTime >= patience)
        {
            currentSpeech = "Never mind, I'll look elsewhere.";
            StartLeaving();
        }
    }

    // Finds the closest waiting customer within range of a position (used by GrabAndThrow).
    public static Customer FindWaitingNear(Vector3 position, float range)
    {
        Customer best = null;
        float bestDistance = range;

        foreach (Customer customer in waitingCustomers)
        {
            float distance = Vector3.Distance(position, customer.transform.position);
            if (distance <= bestDistance)
            {
                best = customer;
                bestDistance = distance;
            }
        }

        return best;
    }

    // Called by GrabAndThrow when the player hands over a painting.
    public DeliveryResult ReceivePainting(PaintingItem painting)
    {
        if (state != State.Waiting || painting == null)
            return DeliveryResult.NotWaiting;

        if (painting.PaintingName != requestedPainting)
        {
            currentSpeech = "That's not it! I want the painting \"" + requestedPainting + "\".";
            return DeliveryResult.WrongPainting;
        }

        if (gameUI != null)
            gameUI.AddMoney(painting.Price);

        if (playerEnergy != null)
            playerEnergy.TakeDamage(energyCost);

        currentSpeech = "Thank you!";
        StartLeaving();
        return DeliveryResult.Accepted;
    }

    // ---------- Leaving ----------

    void StartLeaving()
    {
        // Customers who only browsed leave quietly.
        if (state == State.Browsing)
            currentSpeech = "";

        state = State.Leaving;
        leaveStartTime = Time.time;
        waitingCustomers.Remove(this);

        if (currentBuyer == this)
            currentBuyer = null;
    }

    void UpdateLeaving()
    {
        if (exitPoint == null)
        {
            Despawn();
            return;
        }

        MoveToward(exitPoint.position);

        if (FlatDistance(rb.position, exitPoint.position) <= arriveDistance ||
            Time.time - leaveStartTime >= maxLeaveTime)
            Despawn();
    }

    void Despawn()
    {
        Despawned?.Invoke(this);
        Destroy(gameObject);
    }

    

    void MoveToward(Vector3 destination)
    {
        Vector3 direction = destination - rb.position;
        direction.y = 0f;

        if (direction.magnitude <= arriveDistance * 0.5f)
        {
            Stop();
            return;
        }

        Vector3 velocity = direction.normalized * speed;
        velocity.y = rb.linearVelocity.y; // keep gravity working
        rb.linearVelocity = velocity;

        FaceDirection(direction);
    }

    void Stop()
    {
        rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
    }

    void FaceDirection(Vector3 direction)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f) return;

        rb.MoveRotation(Quaternion.LookRotation(direction));
    }

    static float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }
}