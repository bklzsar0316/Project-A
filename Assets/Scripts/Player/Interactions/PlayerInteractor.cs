using System;
using UnityEngine;

namespace Player
{
    public class PlayerInteractor : MonoBehaviour
    {
        public static PlayerInteractor Instance { get; private set; }

        [SerializeField] private Camera cam;
        [SerializeField] private float rayDistance;
        [SerializeField] private Transform productHoldPoint;

        private IInteractable _heldItem;

        public Camera RayCamera => cam;
        public Transform ProductHoldPoint => productHoldPoint;
        public IInteractable HeldItem => _heldItem;
        public event Action<IInteractable> Interacted;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            if (productHoldPoint == null && cam != null)
            {
                productHoldPoint = cam.transform.Find("HoldPoint");
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void OnEnable()
        {
            InputController.Instance.InteractPressed += TryInteract;
        }

        private void OnDisable()
        {
            if (InputController.Instance != null)
            {
                InputController.Instance.InteractPressed -= TryInteract;
            }
        }

        private void TryInteract()
        {
            if (_heldItem != null)
            {
                IInteractable target = _heldItem;
                target.Interact();
                Interacted?.Invoke(target);
                return;
            }

            if (cam == null)
            {
                Debug.Log("Kamera atamayi unutmussunuz");
            }
            else
            {
                Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit, rayDistance))
                {
                    IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();
                    if (interactable != null)
                    {
                        interactable.Interact();
                        Interacted?.Invoke(interactable);
                    }
                }
            }
        }

        public bool TryHold(IInteractable item)
        {
            if (item == null || _heldItem != null)
            {
                return false;
            }

            _heldItem = item;
            return true;
        }

        public void ReleaseHeld(IInteractable item)
        {
            if (_heldItem == item)
            {
                _heldItem = null;
            }
        }

        public bool TryRaycast(
            out RaycastHit hit,
            float distance,
            QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore)
        {
            hit = default;
            if (cam == null) return false;

            Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            return Physics.Raycast(ray, out hit, distance, Physics.DefaultRaycastLayers, triggerInteraction);
        }
    }
}
