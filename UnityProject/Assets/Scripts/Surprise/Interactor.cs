using UnityEngine;

namespace AE
{
    public class Interactor : MonoBehaviour
    {
        [Header("Interaction Settings")]
        public float interactionDistance = 3f;
        public LayerMask interactionLayer;
        public Transform interactionOrigin;

        [SerializeField]
        private Inventory inventory;

        private bool _isRaycasting;
        private IInteractable _interactableContainer;
        private ICollectable _collectableContainer;
        
        
        [SerializeField] private GameObject handUI;
        [SerializeField] private GameObject squareUI;


        private void Update()
        {
            CheckRaycast();

            if (Input.GetKeyDown(KeyCode.E))
            {
                Interact();
            }
        }

        private void CheckRaycast()
        {
            RaycastHit hit;
            if (Physics.Raycast(interactionOrigin.position, interactionOrigin.forward, out hit, interactionDistance, interactionLayer))
            {
                if (!_isRaycasting)
                {
                    _isRaycasting = true;
                    _interactableContainer = hit.collider.GetComponent<IInteractable>();
                    _collectableContainer = hit.collider.GetComponent<ICollectable>();
                    
                    
                    SwitchUI();
                    Debug.Log(_interactableContainer);
                }
            }
            else
            {
                if (_isRaycasting)
                {
                    Debug.Log("juz nie");
                    _isRaycasting = false;
                    _interactableContainer = null;
                    _collectableContainer = null;
                    
                    SwitchUI();
                }
            }
        }

        private void Interact()
        {
            _interactableContainer?.Interact();
            _collectableContainer?.Collect(inventory);
        }
        
        private void SwitchUI()
        {
            if (handUI != null && squareUI != null)
            {
                handUI.SetActive(!handUI.activeSelf);
                squareUI.SetActive(!handUI.activeSelf);
            }
        }
    }
}