using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerInteractor : MonoBehaviour
{
    public float InteractDistance = 2;
    public InputActionReference interactAction;
    public Interactable CurrentLookedAtInteractable => currentLookedAtInteractable;
    /// <summary>
    /// What the player is currently looking at, if anything...
    /// </summary>
    private Interactable currentLookedAtInteractable;
    private PlayerInventory playerInventory;
    public PlayerInventory PlayerInventory => playerInventory;

    void Start()
    {
        playerInventory = GetComponent<PlayerInventory>();
    }

    private void Update()
    {
        Transform camaraTransform = Camera.main.transform;
        RaycastHit raycastHitInfo;
        bool didRaycastHit = Physics.Raycast(camaraTransform.position, camaraTransform.forward, out raycastHitInfo, InteractDistance);
    
           
        Debug.DrawRay(Camera.main.transform.position, Camera.main.transform.forward * InteractDistance, Color.red);
        if (didRaycastHit)
        {
            var hitObject = raycastHitInfo.collider.gameObject;
            Debug.Log("raycast hit... " + hitObject.name);
            var interactable = hitObject.GetComponentInParent<Interactable>();

            if (interactable != null)
            {
                currentLookedAtInteractable = interactable;
            }
            else
            {
                currentLookedAtInteractable = null;
            }

            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                if (currentLookedAtInteractable != null)
                {
                    currentLookedAtInteractable.Interact(this);
                }
            }
        }
    }
    private void OnEnable()
    {
        interactAction.action.Enable();
        // interactAction.action.performed += OnInteractPerformed;
    }

    private void OnInteractPerformed(InputAction.CallbackContext callbackContext)
    {
        // do interact logic 
        Debug.Log("Interact button pressed");
        if (currentLookedAtInteractable != null)
        {
            currentLookedAtInteractable.Interact(this);
        }
    }
}
