using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnerChunks : MonoBehaviour
{
    public Transform player;

    public int safeCount = 5;
    public int safeChunks = 5;
    public DifficultManager difficult;
    public List<GameObject> chunksSafe = new List<GameObject>();
    public List<GameObject> chunksEasy = new List<GameObject>();
    public List<GameObject> chunksMedium = new List<GameObject>();
    public List<GameObject> chunksHard = new List<GameObject>();
    public List<GameObject> chunksArhive = new List<GameObject>();

    [Header("Settings")]
    public int chunksOnScreen = 15;
    public float chunkLength = 5f;
    public float distansToDelete = 100f;

    public float spawnZ = 0f;

    private void Start()
    {
        for (int i = 0; i < chunksOnScreen; i++)
        {
            SpawnChunk();
        }
        difficult.difficult = 1;
    }

    private void Update()
    {
        if (player.position.z - distansToDelete > chunksArhive[0].transform.position.z)
        {
            SpawnChunk();
            DeleteChunk();
        }
    }
    void SpawnChunk()
    {
        GameObject chunk = Instantiate(GetRandomChunk(), Vector3.forward * spawnZ, Quaternion.identity);
        chunksArhive.Add(chunk);
        spawnZ += chunkLength;
    }

    void DeleteChunk()
    {
        Destroy(chunksArhive[0]);
        chunksArhive.RemoveAt(0);
    }

    GameObject GetFromList(List<GameObject> list)
    {
        int index = Random.Range(0, list.Count);
        return list[index];
    }

    GameObject GetRandomChunk()
    {
        int rand = Random.Range(0, 100);

        if (difficult.difficult == 0)
        {
            return GetFromList(chunksSafe);
        }
        else if (difficult.difficult == 1 && safeChunks == 0)
        {
            if (rand < 50) return GetFromList(chunksSafe);
            else if (rand < 90)
            {
                safeChunks += safeCount;
                return GetFromList(chunksEasy);
            }
            else
            {
                safeChunks += safeCount;
                return GetFromList(chunksMedium);
            }
        }
        else if (difficult.difficult == 2 && safeChunks == 0)
        {
            if (rand < 20) return GetFromList(chunksSafe);
            else if (rand < 60)
            {
                safeChunks += safeCount;
                return GetFromList(chunksEasy);
            }
            else if (rand < 90)
            {
                safeChunks += safeCount;
                return GetFromList(chunksMedium);
            }
            else
            {
                safeChunks += safeCount;
                return GetFromList(chunksHard);
            }
        }
        else if (difficult.difficult == 3 && safeChunks == 0)
        {
            if (rand < 10) return GetFromList(chunksSafe);
            else if (rand < 30)
            {
                safeChunks += safeCount;
                return GetFromList(chunksEasy);
            }
            else if (rand < 70)
            {
                safeChunks += safeCount;
                return GetFromList(chunksMedium);
            }
            else
            {
                safeChunks += safeCount;
                return GetFromList(chunksHard);
            }
        }
        else
        {
            safeChunks--;
            return GetFromList(chunksSafe);
        }
    }
}
