using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [SerializeField] private GameObject itemPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private int poolSize = 20;
    [SerializeField] private int spawnCount = 10;

    private Queue<GameObject> pool = new Queue<GameObject>();
    private HashSet<int> usedPoints = new HashSet<int>();

    private void Start()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(itemPrefab, transform);
            obj.SetActive(false);
            obj.GetComponent<ItemPickup>().SetSpawner(this);
            pool.Enqueue(obj);
        }

        spawnCount = Mathf.Min(spawnCount, spawnPoints.Length);

        for (int i = 0; i < spawnCount; i++)
        {
            SpawnItem();
        }
    }

    public void SpawnItem()
    {
        if (pool.Count == 0)
        {
            GameObject extra = Instantiate(itemPrefab, transform);
            extra.SetActive(false);
            extra.GetComponent<ItemPickup>().SetSpawner(this);
            pool.Enqueue(extra);
        }

        int index = GetFreeSpawnIndex();
        usedPoints.Add(index);

        GameObject item = pool.Dequeue();
        item.transform.position = spawnPoints[index].position;
        item.SetActive(true);
    }

    private int GetFreeSpawnIndex()
    {
        List<int> free = new List<int>();

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (!usedPoints.Contains(i))
                free.Add(i);
        }

        if (free.Count == 0)
            return Random.Range(0, spawnPoints.Length);

        return free[Random.Range(0, free.Count)];
    }

    public void ReturnToPool(GameObject item)
    {
        Vector3 pos = item.transform.position;

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (spawnPoints[i].position == pos)
            {
                usedPoints.Remove(i);
                break;
            }
        }

        item.SetActive(false);
        pool.Enqueue(item);
    }
}
