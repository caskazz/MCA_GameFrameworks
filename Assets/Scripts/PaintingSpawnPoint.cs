using UnityEngine;

public class PaintingSpawnPoint : MonoBehaviour
{
    [SerializeField] private float respawnDelay = 5f;
    [SerializeField] private float takenDistance = 0.5f;
    [SerializeField] private PaintingItem[] paintingPrefabs;

    private PaintingItem current;
    private float respawnTime = -1f;

    void Start()
    {
        Spawn();
    }

    void Update()
    {
        if (current != null && Vector3.Distance(current.transform.position, transform.position) <= takenDistance)
            return;

        if (respawnTime < 0f)
            respawnTime = Time.time + respawnDelay;

        if (Time.time >= respawnTime)
            Spawn();
    }

    void Spawn()
    {
        PaintingItem prefab = paintingPrefabs[Random.Range(0, paintingPrefabs.Length)];
        current = Instantiate(prefab, transform.position, transform.rotation);
        respawnTime = -1f;
    }
}