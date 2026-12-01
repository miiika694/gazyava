using UnityEngine;

public class Intrier : MonoBehaviour
{
    public void Update()
    {
        if (PlayerMovement.inst == null)
            return;

        Vector3 direction = PlayerMovement.inst.transform.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
    }
}
