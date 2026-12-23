using TMPro;
using UnityEngine;
using System;
using System.IO;
using System.Text;
using Unity.VisualScripting.FullSerializer;
using System.Collections.Generic;

public class NPCBehaviour : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text; 
    [HideInInspector] public bool isInteracting = false;
    [HideInInspector] public int index = 0;
    public List<int> questHoldingID;
    [SerializeField] Dialogues dialogues;


    private void Start()
    {
        text = GameManager.instance.GetComponent<UIPanelManager>().textBubble.GetComponentInChildren<TextMeshProUGUI>();
        text.text = "";
        index++;
    }

    private void Update()
    {
        if (isInteracting == true && Input.GetMouseButtonDown(0)) { Story(); index++; }
    }

    public void Story()
    {
        if (index < dialogues.dialogues.Count)
        {
            text.text = dialogues.dialogues[index];
        }
        else
        {
            GameManager.instance.GetComponent<UIPanelManager>().OpenTextBubble();
            index = 0;
            isInteracting = false;
            trigger_new_quest();
        }
    }

    public void trigger_new_quest() 
    {
        QuestManager.instance.end_quest(questHoldingID);
    }

}
