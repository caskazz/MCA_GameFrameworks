using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CostumerSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Customer[] customerPrefabs;
    [SerializeField] private Transform player;

    [Header("Store Layout")]
    [Tooltip("Where customers appear (the store entrance).")]
    [SerializeField] private Transform entrance;
    [Tooltip("Where customers walk to when they leave. Defaults to the entrance.")]
    [SerializeField] private Transform exitPoint;
    [Tooltip("Spots in front of the paintings where customers stop and look. Use each point's forward arrow to face the painting.")]
    [SerializeField] private Transform[] browsePoints;

    [Header("Timing")]
    [Tooltip("Random time (seconds) between customer arrivals.")]
    [SerializeField] private Vector2 spawnIntervalRange = new Vector2(10f, 25f);
    [SerializeField] private float firstSpawnDelay = 2f;
    [SerializeField] private float invisibleTime = 1f;
    [SerializeField] private int maxCustomers = 4;
    [Range(0f, 1f)]
    [SerializeField] private float spawnChance = 0.8f;

    private readonly List<Customer> activeCustomers = new List<Customer>();
    private float nextSpawnTime;

    void Start()
    {
        nextSpawnTime = Time.time + firstSpawnDelay;
    }

    void Update()
    {
        if (Time.time < nextSpawnTime) return;

        ScheduleNextSpawn();

        if (activeCustomers.Count >= maxCustomers) return;
        if (activeCustomers.Count > 0 && Random.value > spawnChance) return;

        SpawnCustomer();
    }

    void ScheduleNextSpawn()
    {
        nextSpawnTime = Time.time + Random.Range(spawnIntervalRange.x, spawnIntervalRange.y);
    }

    void SpawnCustomer()
    {
        if (customerPrefabs == null || customerPrefabs.Length == 0 || entrance == null || player == null) return;

        Customer prefab = customerPrefabs[Random.Range(0, customerPrefabs.Length)];
        Customer customer = Instantiate(prefab, entrance.position, entrance.rotation);
        customer.Initialize(player, browsePoints, exitPoint != null ? exitPoint : entrance);
        customer.Despawned += OnCustomerDespawned;
        activeCustomers.Add(customer);

        StartCoroutine(HideTemporarily(customer));
    }

    IEnumerator HideTemporarily(Customer customer)
    {
        Renderer[] renderers = customer.GetComponentsInChildren<Renderer>();
        foreach (Renderer r in renderers)
            r.enabled = false;

        yield return new WaitForSeconds(invisibleTime);

        foreach (Renderer r in renderers)
        {
            if (r != null)
                r.enabled = true;
        }
    }

    void OnCustomerDespawned(Customer customer)
    {
        customer.Despawned -= OnCustomerDespawned;
        activeCustomers.Remove(customer);
    }
}