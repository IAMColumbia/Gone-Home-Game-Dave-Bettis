using UnityEngine;
using UnityEngine.UI;


/// <summary>
/// Change the color of the reticle when the player is looking at an interactable object.
/// </summary>
public class Reticle : MonoBehaviour
{
    [SerializeField] private PlayerInteractor playerInteractor;
    [SerializeField] private Image reticleImage;

    [SerializeField] private Color neutralColor, interactableColor;


    private void Start()
    {
        reticleImage.color = neutralColor;
    }

    void LateUpdate()
    {
        var interactable = playerInteractor.CurrentLookedAtInteractable;

        // if the player is actually looking at something...
        if (interactable != null)
        {
            reticleImage.color = interactableColor;
        }
        else
        {
            // we know we're not looking at anything here, so set the neutral color.
            reticleImage.color = neutralColor;
        }
    }
        
    
}
    
