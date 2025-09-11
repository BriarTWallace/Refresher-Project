using UnityEngine;
using System.Collections;

public class DamageZone : MonoBehaviour
{
    [SerializeField] int damageAmount = 10;
    [SerializeField] float damageInterval = 2f;

    Coroutine damageCoroutine;

    void OnTriggerEnter(Collider other)
    {
        if( other.CompareTag("Player"))
        {
            PlayerHealth ph = other.GetComponent<PlayerHealth>();
            if (ph != null )
            {
                ph.TakeDamge(damageAmount);
                damageCoroutine = StartCoroutine(DoDamageOverTime(ph));
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && damageCoroutine != null)
        {
            StopCoroutine(damageCoroutine);
            damageCoroutine = null;
        }
    }

    IEnumerator DoDamageOverTime(PlayerHealth ph)
    {
        while(true)
        {
            yield return new WaitForSeconds(damageInterval);
            ph.TakeDamge(damageAmount);
        }
    }



}
