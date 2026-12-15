using UnityEngine;

public class EscapeCheck : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
        TryHit(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryHit(other);
    }

    private void TryHit(Collider other)
    {


        if (other.TryGetComponent<HeroTarget>(out var heroTarget))
        {
            heroTarget.Escape();
        }
    }
}
