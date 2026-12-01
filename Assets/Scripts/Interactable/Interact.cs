using UnityEngine;

public class Interact : MonoBehaviour
{
    private Ray ray;
    [SerializeField] private LayerMask interactableLayerMask;
    private void Awake()
    {
        ray = new Ray();
    }

    public void InteractMethod()
    {
        ray.origin= PlayerMovement.inst.playerCamera.transform.position;
        ray.direction = PlayerMovement.inst.playerCamera.transform.forward;
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, interactableLayerMask))
        {
            if (hit.collider.TryGetComponent(out IInteractable interactable))
            {
                Debug.Log("Asdasdzxcdsf");
                interactable.IUse();
            }
        }
    }
}
