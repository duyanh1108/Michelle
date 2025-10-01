using System.Collections;
using UnityEngine;

public class SewerSuffocationZone : MonoBehaviour
{
    [SerializeField] private int oxygenLossRate = 1;
    [SerializeField] private float drainInterval = 1f;

    private Coroutine suffocationRoutine;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            suffocationRoutine = StartCoroutine(DrainOxygen());
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (suffocationRoutine != null)
            {
                StopCoroutine(suffocationRoutine);
                suffocationRoutine = null;
            }
        }
    }

    IEnumerator DrainOxygen()
    {
        while (true)
        {
            Managers.Player.ChangeOxygen(-oxygenLossRate);
            yield return new WaitForSeconds(drainInterval);
        }
    }
}
