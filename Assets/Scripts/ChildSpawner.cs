using System.Collections.Generic;
using UnityEngine;

public class ChildSpawner : MonoBehaviour
{
    [SerializeField] private ChildFollower childPrefab;
    [SerializeField] private Transform target;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float ringDistance = 20f;

    [SerializeField] private Vector2 spawnIntervalRange = new Vector2(5f, 15f);
    [SerializeField] private int maxActiveChildren = 3;
    [Range(0f, 1f)]
    [SerializeField] private float spawnChance = 0.7f;

    private readonly List<ChildFollower> children = new List<ChildFollower>();
    private float nextSpawnTime;

    void Start()
    {
        ScheduleNext();
    }

    void Update()
    {
        if (Time.time < nextSpawnTime) return;
        ScheduleNext();

        children.RemoveAll(c => c == null);

        if (children.Count >= maxActiveChildren) return;
        if (Random.value > spawnChance) return;
        if (childPrefab == null || target == null) return;

        ChildFollower child = Instantiate(childPrefab, GetSpawnPosition(), Quaternion.identity);
        child.Initialize(target);
        children.Add(child);
    }

    void ScheduleNext()
    {
        nextSpawnTime = Time.time + Random.Range(spawnIntervalRange.x, spawnIntervalRange.y);
    }

    Vector3 GetSpawnPosition()
    {
        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
            if (point != null) return point.position;
        }

        Vector2 dir = Random.insideUnitCircle.normalized;
        return target.position + new Vector3(dir.x, 0f, dir.y) * ringDistance;
    }
}