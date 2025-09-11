using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] PlayerHealthSO healthSO;

    public void TakeDamge(int amount)
    {
        if (healthSO == null) return;

        healthSO.ModifyHealth(-Mathf.Abs(amount));

        if (healthSO.currentHealth <= 0)
        {
            Debug.Log("You died.");
        }
    }
}
