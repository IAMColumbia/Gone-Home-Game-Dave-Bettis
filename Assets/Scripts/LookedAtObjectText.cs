using TMPro;
using UnityEngine;


/// <summary>
/// Controls UI Text that should display the display text for the currently looked at interactable object.
/// If there is no currently looked at object, don't show any text.
/// </summary>
public class LookedAtObjectText : MonoBehaviour
{
   [SerializeField] private PlayerInteractor playerInteractor;
    [SerializeField] private TMP_Text textLabel;

     void LateUpdate()
    {

       var interactable = playerInteractor.CurrentLookedAtInteractable;

        // if the player is actually looking at something...
        if (interactable != null)
        {
            textLabel.text = interactable.GetDisplayText(playerInteractor);
        }
        else
        {
            // we know we're not looking at anything here, so set the text to empty.
            textLabel.text = string.Empty;
        }
        
           
        
    }
}
