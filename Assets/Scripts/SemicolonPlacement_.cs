using UnityEngine;

public class SemicolonPlacement_ : MonoBehaviour
{
    public UI UI;
    public SemicolonPlacementBox SemicolonPlacementBox;
	public GameStateManager GameStateManager;

    public void CheckSemicolonPlacement()
    {
        if (!SemicolonPlacementBox.SemicolonInRightSpot && GameStateManager.CurrentState == GameState.Gameplay)
        {
            UI.SendText();
        }
    }
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
