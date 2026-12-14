using UnityEngine;

public class ReadStickyNote : Interactable
{
    [SerializeField] private GameObject notePanel;

    protected override void DoInteract(PlayerInteractor playerInteractor)
    {
        if (notePanel != null)
        {
            notePanel.SetActive(!notePanel.activeSelf);
        }
    }
}
