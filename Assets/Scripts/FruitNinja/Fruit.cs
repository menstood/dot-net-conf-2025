using UnityEngine;

public class Fruit : MonoBehaviour
{
    public GameObject whole;
    public GameObject sliced;
    public GameObject TopSlice;
    public GameObject BottomSlice;

    private Rigidbody fruitRigidbody;
    private Collider fruitCollider;
    public ParticleSystem juiceEffect;

    public int points = 1;

    private void Awake()
    {
        fruitRigidbody = GetComponent<Rigidbody>();
        fruitCollider = GetComponent<Collider>();
    }

    public void Slice(Vector3 direction, Vector3 position, float force)
    {
        // Disable the whole fruit
        fruitCollider.enabled = false;
        whole.SetActive(false);

        // Enable the sliced fruit
        sliced.SetActive(true);
        juiceEffect.Play();

        // Add points to score
        if (GameManager.Instance.IsGameActive())
        {
            GameManager.Instance.AddScore(points);
        }

        // Rotate based on the slice angle
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        sliced.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        Rigidbody[] slices = sliced.GetComponentsInChildren<Rigidbody>();

        // Add a force to each slice based on the blade direction
        foreach (Rigidbody slice in slices)
        {
            slice.linearVelocity = fruitRigidbody.linearVelocity;
            slice.AddForceAtPosition(direction * force, position, ForceMode.Impulse);
        }

        // Schedule return to pool after slice effect
        StartCoroutine(ReturnToPoolAfterDelay(2f));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Blade blade = other.GetComponent<Blade>();
            Slice(blade.direction, blade.transform.position, blade.sliceForce);
        }
    }
    public void ResetFruit()
    {
        // Reset the fruit to its initial state
        fruitCollider.enabled = true;
        whole.SetActive(true);
        sliced.SetActive(false);
        TopSlice.transform.localPosition = Vector3.zero;
        TopSlice.transform.localRotation = Quaternion.identity;
        BottomSlice.transform.localPosition = Vector3.zero;
        BottomSlice.transform.localRotation = Quaternion.identity;
        juiceEffect.Stop();
    }

    private System.Collections.IEnumerator ReturnToPoolAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        
        // Find spawner and return to pool
        Spawner spawner = FindFirstObjectByType<Spawner>();
        if (spawner != null)
        {
            spawner.ReturnToPool(this);
        }
    }
}
