using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Spawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public float spawnInterval = 1f;
    public Fruit[] fruitPrefabs;
    public int maxSpawn = 10;
    
    [Header("Spawn Area")]
    public float spawnAreaWidth = 8f;
    public float spawnHeight = 6f;
    
    [Header("Physics")]
    public float minForce = 8f;
    public float maxForce = 15f;
    public float horizontalSpread = 2f;
    public float minTorque = -10f;
    public float maxTorque = 10f;
    
    [Header("Object Pooling")]
    public int poolSize = 20;
    
    private Queue<Fruit> fruitPool = new Queue<Fruit>();
    private List<Fruit> activeFruits = new List<Fruit>();
    private Coroutine spawnCoroutine;
    
    private void Start()
    {
        InitializePool();
        // Don't start spawning automatically - wait for GameManager
    }
    
    private void InitializePool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            Fruit fruit = CreateRandomFruit();
            fruit.gameObject.SetActive(false);
            fruitPool.Enqueue(fruit);
        }
    }
    
    private Fruit CreateRandomFruit()
    {
        if (fruitPrefabs.Length == 0) return null;
        
        Fruit prefab = fruitPrefabs[Random.Range(0, fruitPrefabs.Length)];
        Fruit fruit = Instantiate(prefab, transform);
        
        // Disable gravity on existing Rigidbody
        Rigidbody rb = fruit.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = false;
        }
        
        // Reset the fruit to initial state
        fruit.ResetFruit();
        
        return fruit;
    }
    
    public void StartSpawning()
    {
        if (spawnCoroutine == null)
        {
            spawnCoroutine = StartCoroutine(SpawnRoutine());
        }
    }
    
    public void StopSpawning()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
    }
    
    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            if (activeFruits.Count < maxSpawn)
            {
                SpawnFruit();
            }
            
            yield return new WaitForSeconds(spawnInterval);
        }
    }
    
    private void SpawnFruit()
    {
        Fruit fruit = GetPooledFruit();
        if (fruit == null) return;
        
        // Reset fruit state
        fruit.ResetFruit();
        
        // Position
        float randomX = Random.Range(-spawnAreaWidth / 2f, spawnAreaWidth / 2f);
        Vector3 spawnPosition = new Vector3(randomX, transform.position.y, 0f);
        fruit.transform.position = spawnPosition;
        fruit.transform.rotation = Random.rotation;
        
        // Reset physics
        Rigidbody rb = fruit.GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        
        // Ensure gravity is enabled for movement
        rb.useGravity = true;
        
        // Apply force
        float forceY = Random.Range(minForce, maxForce);
        float forceX = Random.Range(-horizontalSpread, horizontalSpread);
        rb.AddForce(new Vector3(forceX, forceY, 0), ForceMode.Impulse);
        
        // Apply torque
        float torque = Random.Range(minTorque, maxTorque);
        rb.AddTorque(new Vector3(0, 0, torque));
        
        // Activate
        fruit.gameObject.SetActive(true);
        activeFruits.Add(fruit);
        
        // Schedule cleanup after some time
        StartCoroutine(CleanupFruit(fruit, 5f));
    }
    
    private Fruit GetPooledFruit()
    {
        if (fruitPool.Count > 0)
        {
            return fruitPool.Dequeue();
        }
        
        // Pool exhausted, create new fruit if under pool limit
        if (transform.childCount < poolSize * 2)
        {
            return CreateRandomFruit();
        }
        
        return null;
    }
    
    public void ReturnToPool(Fruit fruit)
    {
        activeFruits.Remove(fruit);
        fruit.gameObject.SetActive(false);
        fruit.transform.SetParent(transform);
        fruit.ResetFruit();
        fruitPool.Enqueue(fruit);
    }
    
    private IEnumerator CleanupFruit(Fruit fruit, float delay)
    {
        yield return new WaitForSeconds(delay);
        
        // Check if fruit is still active and fell below screen
        if (fruit != null && fruit.gameObject.activeInHierarchy && fruit.transform.position.y < spawnHeight - 2f)
        {
            ReturnToPool(fruit);
        }
    }
    
    private void OnDrawGizmosSelected()
    {
        // Draw spawn area
        Gizmos.color = Color.yellow;
        Vector3 center = new Vector3(0, spawnHeight, 0);
        Vector3 size = new Vector3(spawnAreaWidth, 0.5f, 1f);
        Gizmos.DrawWireCube(center, size);
    }
}
