using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class ShopController : MonoBehaviour
{
    private float WIDTH;
    private float HEIGHT;

    private int GRID_WIDTH = 6;
    private int GRID_HEIGHT = 2;
    private int GRID_SIZE = 64;

    [SerializeField] List<GameObject> itemsForSale;
    [SerializeField] GameObject refSlot;

    void Start()
    {
        itemsForSale = new List<GameObject>();
        refSlot.GetComponent<RectTransform>().SetParent(gameObject.GetComponent<RectTransform>());
        WIDTH = gameObject.GetComponent<RectTransform>().rect.width;
        HEIGHT = gameObject.GetComponent<RectTransform>().rect.height;
    }

    void grid_init() 
    {
        for (int i = 0; i < itemsForSale.Count; i++) 
        {
            Instantiate(refSlot, new Vector3(GRID_SIZE * i, 128, 0), Quaternion.identity);
        }
    }

    void Update()
    {
        
    }
}
