using UnityEngine;
using System;

[Serializable]
public class DialogueNode
{
    public string speakerName; 
    [TextArea(3, 5)]         
    public string text;       
    public DialogueResponse[] responses; // Варианты ответов
    public DialogueEvent[] events;       // События при выборе
}

[Serializable]
public class DialogueResponse
{
    public string text;   
    public DialogueNode nextNode; // Следующий узел
    public bool isAvailable = true; // Доступен ли ответ
}

[Serializable]
public class DialogueEvent
{
    public enum EventType { AddQuest, ChangeReputation }
    public EventType eventType;
    public string eventData; // Параметры (например, "quest_1")
}