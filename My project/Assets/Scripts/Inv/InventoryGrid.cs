using System.Collections;
using System.Collections.Generic;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using Unity.VisualScripting;
using UnityEditor.TerrainTools;
using UnityEngine;
using UnityEngine.EventSystems;

public enum GridState 
{
    DEFAULT,
    RIGHT_CLICK
}

public class InventoryGrid : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    const float SPRITE_WIDTH = 64f;
    const float SPRITE_HEIGHT = 64f;

    int GRID_WIDTH = 10;
    int GRID_HEIGHT = 5;

    public bool activationTrigger;
    bool highlightTrigger;

    RectTransform rectTransform;
    Vector2 mouseGridPos;

    [SerializeField] RectTransform highlight;
    public Vector2Int selectedCell;
    InventoryItem selectedItem;
    RectTransform selectedItemRect;

    public GridState state = GridState.DEFAULT;

    public GameObject armorCell;
    public GameObject weaponCell;
    public GameObject hoodCell;
    bool isUniqueCellsExist = true;
    GridCellComponent selectedEquipCell;

    public InventoryItem[,] itemMap = null;
    public List<GameObject> itemPrefab;


    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        if (armorCell == null) isUniqueCellsExist = false;
    }

    private void Start()
    {
        highlight.SetParent(rectTransform);

        InitGrid(GRID_WIDTH, GRID_HEIGHT);

        for (int i = 0; i < itemPrefab.Count; i++) 
        {
            GameObject prefab = Instantiate(itemPrefab[i]);
            InventoryItem item = prefab.GetComponent<InventoryItem>();
            PlaceItem(item, i + 1, 0);
        }
    }

    private void Update()
    {
        if (activationTrigger && state == GridState.DEFAULT)
        {
            if (highlightTrigger)
            {
                highlight.localPosition = new Vector3(
                    ((int)((Input.mousePosition.x - rectTransform.position.x) / SPRITE_WIDTH)) * SPRITE_HEIGHT,
                    ((int)((Input.mousePosition.y - rectTransform.position.y) / SPRITE_HEIGHT)) * SPRITE_HEIGHT,
                    highlight.localPosition.z);
            }

            if (selectedItemRect != null) { selectedItemRect.position = Input.mousePosition; }
            if (Input.GetMouseButtonDown(0))
            {
                selectedCell = GetCellPos(Input.mousePosition);
                if (selectedItem == null)
                {
                    if (itemMap[selectedCell.x, selectedCell.y] != null)
                    {
                        selectedItem = PickUpItem(selectedCell.x, selectedCell.y);
                        selectedItemRect = selectedItem.GetComponent<RectTransform>();
                    }
                }
                else
                {
                    if (itemMap[selectedCell.x, selectedCell.y] != null) { return; }
                    PlaceItem(selectedItem, selectedCell.x, selectedCell.y);
                    selectedItem = null;
                    selectedItemRect = null;
                }
            }
        }
    }

    private void InitGrid(int _width, int _height)
    {
        itemMap = new InventoryItem[_width, _height];
        Vector2 size = new Vector2();
        size.x = SPRITE_WIDTH * _width; size.y = SPRITE_HEIGHT * _height;
        rectTransform.sizeDelta = size;
    }

    public Vector2Int GetCellPos(Vector2 _mousePos)
    {
        mouseGridPos.x = _mousePos.x - rectTransform.position.x;
        mouseGridPos.y = rectTransform.position.y - _mousePos.y;

        Vector2Int cell = new Vector2Int();
        cell.x = (int) (mouseGridPos.x / SPRITE_WIDTH);
        cell.y = (int)(mouseGridPos.y / SPRITE_HEIGHT);
        return cell;
    }

    public void PlaceItem(InventoryItem item, int posx, int posy)
    {
        if (!IsWithinBoundry(posx, posy)) { return; }
        RectTransform itemRectTransform = item.GetComponent<RectTransform>();
        itemRectTransform.SetParent(transform);

        itemMap[posx, posy] = item;

        Vector2 gridPosition = new Vector2();
        gridPosition.x = SPRITE_WIDTH * posx + (SPRITE_WIDTH / 2);
        gridPosition.y = -(SPRITE_HEIGHT * posy + (SPRITE_HEIGHT / 2));
        itemRectTransform.localPosition = gridPosition;
    }

    public InventoryItem PickUpItem(int posx, int posy)
    {
        if (!IsWithinBoundry(posx, posy)) { return null; }
        else
        {
            InventoryItem pickedItem = itemMap[posx, posy];
            itemMap[posx, posy] = null;
            return pickedItem;
        }
    }

    public void StackItem(InventoryItem item)
    {
        PlaceItem(item, 0, 0);
        
        for (int w = 0; w < GRID_WIDTH; w++) 
        {
            for (int h = 0; h < GRID_HEIGHT; h++) 
            {
                print(itemMap[w, h]);
            }
        }
    }

    private bool IsWithinBoundry(int x, int y)
    {
        if (x < 0 || y < 0) return false;
        if (x >= GRID_WIDTH || y >= GRID_HEIGHT) return false;
        else return true;
    }

    public bool is_there_item(Vector3 mousePosition) 
    {
        Vector2Int cell = GetCellPos(Input.mousePosition);
        if (isUniqueCellsExist)
        {
            GridCellComponent gridCell;
            gridCell = armorCell.GetComponent<GridCellComponent>();
            if (armorCell != null && gridCell.item != null && gridCell.isHovering) { selectedEquipCell = gridCell; return true; }
            gridCell = hoodCell.GetComponent<GridCellComponent>();
            if (hoodCell != null && gridCell.item != null && gridCell.isHovering) { selectedEquipCell = gridCell; return true; }
            gridCell = weaponCell.GetComponent<GridCellComponent>();
            if (weaponCell != null && gridCell.item != null && gridCell.isHovering) { selectedEquipCell = gridCell; return true; }

            if (!IsWithinBoundry(cell.x, cell.y)) { return false; }
            if (itemMap[cell.x, cell.y] != null) { selectedCell = GetCellPos(Input.mousePosition); return true; }
            else { return false; }
        }

        if (!IsWithinBoundry(cell.x, cell.y)) { return false; }
        if (itemMap[cell.x, cell.y] != null) { selectedCell = GetCellPos(Input.mousePosition); return true; }
        else { return false; }
    }

    public void equip_item() 
    {
        selectedItem = itemMap[selectedCell.x, selectedCell.y];
        if (selectedItem.type == CellType.POTION) return;
        set_cell_type(selectedItem);

        if (!selectedEquipCell.isOccupied)
        {
            selectedItem = PickUpItem(selectedCell.x, selectedCell.y);
            selectedItemRect = selectedItem.GetComponent<RectTransform>();

            selectedItemRect.transform.position = new Vector3
            (selectedEquipCell.transform.position.x,
            selectedEquipCell.transform.position.y,
            1);

            selectedEquipCell.item = selectedItem;
            selectedEquipCell.apply_item_stats();
            selectedEquipCell.isOccupied = true;
            print(selectedEquipCell.item);
        }

        selectedItem = null;
        selectedItemRect = null;
        UIPanelManager.instance.OpenRightClickMenu();
    }

    public void unequip_item()
    {
        if (selectedItem.type == CellType.POTION) return;
        for (int h = 0; h < GRID_HEIGHT; h++) 
        {
            for (int w = 0; w < GRID_WIDTH; w++)
            {
                if (itemMap[w, h] == null) 
                {
                    print(selectedEquipCell.item);
                    selectedItem = selectedEquipCell.item;
                    selectedEquipCell.remove_item_stats();
                    selectedEquipCell.item = null;
                    selectedEquipCell.isOccupied = false;
                    PlaceItem(selectedItem, w, h);
                    break;
                }
            }
        }
        selectedItem = null;
        UIPanelManager.instance.OpenRightClickMenu();
    }

    private void set_cell_type(InventoryItem item) 
    {
        switch (item.type)
        {
            case CellType.ARMOUR:
                selectedEquipCell = armorCell.GetComponent<GridCellComponent>();
                break;
            case CellType.HOOD:
                selectedEquipCell = hoodCell.GetComponent<GridCellComponent>();
                break;
            case CellType.WEAPON:
                selectedEquipCell = weaponCell.GetComponent<GridCellComponent>();
                break;
            default:
                print("Leaked out in Inventory Grid > equip_item()\n");
                break;
        }
    }

    public void use_potion() 
    {
        selectedItem = itemMap[selectedCell.x, selectedCell.y];
        if (selectedItem.type == CellType.POTION) 
        { 
            Stats health = PlayerInputs.instance.gameObject.GetComponent<Character>().statsGroup.statsValue[(int)StatsType.Health];
            if (health.value + selectedItem.health > health.maxValue) health.value = health.maxValue;
            else health.value += selectedItem.health;
            Destroy(selectedItem.gameObject);
            itemMap[selectedCell.x, selectedCell.y] = null;
        }
    }

    public GameObject get_child(int index) 
    {
        return gameObject.transform.GetChild(index + 1).gameObject;
    }

    public void OnPointerEnter(PointerEventData eventData){ highlightTrigger = true; }
    public void OnPointerExit(PointerEventData eventData){ highlightTrigger = false; }
}
