using UnityEngine;

public class InteractableSemicolon : InteractableObject
{
    void Start()
    {
        
    }

    public override void Interact()
    {
        Player.HasSemicolon = true;
        KeyboardInput.ConsumeInteractInput();
        GameEvents.TriggerSemicolonPickup();
        
        SemicolonManager.Instance.ReturnToPool(gameObject);
    }
}
