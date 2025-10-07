using UnityEngine;

public class BrainrotHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
        BrainrotManager.instance.RegisterBrainrot(transform);
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        BrainrotManager.instance.UnregisterBrainrot(transform);
        Destroy(gameObject);
    }

    void OnDisable()
    {
        if (BrainrotManager.instance != null)
            BrainrotManager.instance.UnregisterBrainrot(transform);
    }
}
