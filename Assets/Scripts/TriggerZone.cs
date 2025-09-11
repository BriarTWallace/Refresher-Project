using UnityEngine;
using UnityEngine.Events;

public class TriggerZone : MonoBehaviour
{
    [Header("Trigger Events")]
    public UnityEvent OnEntered;
    public UnityEvent OnExited;


   void Reset()
    {
        Collider col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            OnEntered?.Invoke();
    }


    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            OnExited?.Invoke();
    }
}
