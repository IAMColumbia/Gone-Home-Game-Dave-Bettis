using UnityEngine;

public class Door : Interactable
{
   private Animator animator;

    private const string IsOpenAniParam = "IsOpen";

    public bool isOpen;


    protected virtual void Start()
    {
        animator = GetComponentInParent<Animator>();

        if (animator != null)
        {
            animator.SetBool(IsOpenAniParam, isOpen);

        }
    }

    protected override void DoInteract(PlayerInteractor playerInteractor)
    {
        base.DoInteract(playerInteractor);
        isOpen = !isOpen;
        Debug.Log("Special Door Stuff happens now.");

        if (animator != null)
        {
         animator.SetBool(IsOpenAniParam, isOpen);
        }

    }
}
