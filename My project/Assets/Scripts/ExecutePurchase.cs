using UnityEngine;

public class ExecutePurchase : MonoBehaviour
{
    [SerializeField] GameObject invGrid;
    [SerializeField] GameObject merchGrid;

    public void purchase() 
    {
        InventoryGrid grid = merchGrid.GetComponent<InventoryGrid>();
        InventoryItem item = grid.itemMap[grid.selectedCell.x, grid.selectedCell.y];

        if (PlayerInputs.instance.gameObject.GetComponent<Inventory>().money >= item.prizetag) 
        {
            invGrid.GetComponent<InventoryGrid>().activationTrigger = true;
            invGrid.GetComponent<InventoryGrid>().StackItem(item);
            PlayerInputs.instance.gameObject.GetComponent<Inventory>().money -= item.prizetag;
            invGrid.GetComponent<InventoryGrid>().activationTrigger = false;
        }

        UIPanelManager.instance.OpenRightClickMenu();
    }
}
