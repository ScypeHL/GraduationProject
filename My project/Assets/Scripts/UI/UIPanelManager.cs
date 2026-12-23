using TMPro;
using UnityEngine;


public class UIPanelManager : MonoBehaviour
{
    [SerializeField] GameObject invPanel;
    [SerializeField] GameObject questPanel;
    [SerializeField] GameObject statPanel;
    [SerializeField] GameObject merchantPanel;
    public GameObject textBubble;
    [SerializeField] InventoryGrid invGrid;
    [SerializeField] InventoryGrid merchantGrid;
    [Header("Right Click")]
    [SerializeField] GameObject rightClickMenu;
    [SerializeField] GameObject damagePanel;
    GameObject purchaseButton;

    public static UIPanelManager instance;

    private void Start()
    {
        instance = this;
        PlayerInputs.instance.onRightClick += OpenRightClickMenu;
        purchaseButton = rightClickMenu.gameObject.transform.GetChild(2).gameObject;
        purchaseButton.SetActive(false);
        rightClickMenu.SetActive(false);
        OpenInventoryPanel();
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
    public void OpenDamagePanel() { damagePanel.SetActive(true); damagePanel.GetComponent<DamagePanel>().trigger(); }

    public void OpenRightClickMenu() 
    {
        if (invGrid.activationTrigger)
        {
            execute_right_click(invGrid);
        }
        if (merchantGrid.activationTrigger) 
        {
            purchaseButton.SetActive(true);
            execute_right_click(merchantGrid);
        }
    }

    public void execute_right_click(InventoryGrid grid) 
    {
        if (grid.state == GridState.DEFAULT)
        {
            if (grid.is_there_item(Input.mousePosition))
            {
                grid.state = GridState.RIGHT_CLICK;
                rightClickMenu.transform.position = new Vector3(Input.mousePosition.x + 96, Input.mousePosition.y - 24, 0);
                rightClickMenu.SetActive(true);
            }
        }
        else { grid.state = GridState.DEFAULT; rightClickMenu.SetActive(false); purchaseButton.SetActive(false); }
    }

    public void CloseRightClickMenu() 
    {
        invGrid.state = GridState.DEFAULT;
        rightClickMenu.SetActive(false);
    }
}
