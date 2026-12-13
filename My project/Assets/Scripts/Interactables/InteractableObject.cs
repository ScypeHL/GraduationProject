using System;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.TextCore.Text;

public enum InteractableObjectType 
{
    ENEMY,
    POTION,
    MONEY,
    PORTAL,
    NPC,
    MERCHANT,
    END
}

public class InteractableObject : MonoBehaviour
{

    [SerializeField] string massage;
    public InteractableObjectType type;
    UIPanelManager panelManager;
    [SerializeField] NPCBehaviour npcBehaviour;

    private void Start()
    {
        panelManager = GameManager.instance.GetComponent<UIPanelManager>();
    }

    public void Interact(Inventory inv) 
    {
        switch (type)
        {
            case InteractableObjectType.PORTAL:
                if (massage != "") { GameSceneManager.instance.ExecuteTransition(massage); }
                break;
            case InteractableObjectType.MONEY:
                PickUpObject(inv);
                break;
            case InteractableObjectType.NPC:
                if (npcBehaviour.isInteracting == false)
                {
                    npcBehaviour.isInteracting = true;
                    npcBehaviour.index = 0;
                    panelManager.OpenTextBubble();
                    npcBehaviour.Story();
                }
                break;
            case InteractableObjectType.MERCHANT:
                GameManager.instance.GetComponent<UIPanelManager>().OpenMerchantPanel();
                break;
            case InteractableObjectType.END:
                print("end_intr");
                GameSceneManager.instance.End();
                break;
        }
    }

    public void PickUpObject(Inventory inv)
    {
        inv.AddMoney(Int32.Parse(massage));
        Debug.Log("Picked up! Current Money: " + inv.money);
        Destroy(gameObject);
        //gameObject.SetActive(false);
    }
}
