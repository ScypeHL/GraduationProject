using TMPro;
using UnityEngine;


public class UIPanelManager : MonoBehaviour
{
    [SerializeField] GameObject invPanel;
    [SerializeField] GameObject questPanel;
    [SerializeField] GameObject statPanel;
    [SerializeField] GameObject rightClickMenu;
    [SerializeField] GameObject merchantPanel;
    public GameObject textBubble;
    [SerializeField] InventoryGrid invGrid;
    [SerializeField] InventoryGrid merchantGrid;
    public GameObject detailPanel;
    
    public static UIPanelManager instance;

    private void Start()
    {
        instance = this;
        PlayerInputs.instance.onRightClick += OpenRightClickMenu;
        rightClickMenu.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I)) { OpenInventoryPanel(); }
        if (Input.GetKeyDown(KeyCode.K)) { OpenStatPanel(); }
        if (Input.GetKeyDown(KeyCode.L)) { OpenQuestPanel(); }
        if (Input.GetKeyDown(KeyCode.N)) { OpenMerchantPanel(); }
    }

    public void OpenInventoryPanel() { invPanel.SetActive(!invPanel.activeInHierarchy); questPanel.SetActive(false); invGrid.activationTrigger = !invGrid.activationTrigger; merchantPanel.SetActive(false); }
    public void OpenStatPanel() { statPanel.SetActive(!statPanel.activeInHierarchy); }
    public void OpenQuestPanel() { questPanel.SetActive(!questPanel.activeInHierarchy); invPanel.SetActive(false); }
    public void OpenTextBubble() { textBubble.SetActive(!textBubble.activeInHierarchy); }
    public void OpenMerchantPanel() { merchantPanel.SetActive(!merchantPanel.activeInHierarchy); invPanel.SetActive(false); questPanel.SetActive(false); merchantGrid.activationTrigger = !merchantGrid.activationTrigger; }

    public void OpenRightClickMenu() 
    {
        if (invGrid.activationTrigger)
        {
            execute_right_click(invGrid);
        }
        if (merchantGrid.activationTrigger) 
        {
            execute_right_click(merchantGrid);
        }
    }

    public void execute_right_click(InventoryGrid grid) 
    {
        if (grid.state == InventoryGridState.DEFAULT)
        {/*
            if (invGrid.weaponCell.GetComponent<GridCellComponent>().interact()) 
            {
                invGrid.state = InventoryGridState.RIGHT_CLICK;
                rightClickMenu.transform.position = new Vector3(Input.mousePosition.x + 96, Input.mousePosition.y - 24, 0);
                rightClickMenu.SetActive(true);
            }*/
            if (grid.is_there_item(Input.mousePosition))
            {
                grid.state = InventoryGridState.RIGHT_CLICK;
                rightClickMenu.transform.position = new Vector3(Input.mousePosition.x + 96, Input.mousePosition.y - 24, 0);
                rightClickMenu.SetActive(true);
            }
        }
        else { grid.state = InventoryGridState.DEFAULT; rightClickMenu.SetActive(false); }
    }

    public void CloseRightClickMenu() 
    {
        invGrid.state = InventoryGridState.DEFAULT;
        rightClickMenu.SetActive(false);
    }
}
