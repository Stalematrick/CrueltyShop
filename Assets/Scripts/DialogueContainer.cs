using UnityEngine;

[CreateAssetMenu(fileName = "New Dialogue", menuName = "Dialogue System/Dialogue")]
public class DialogueContainer : ScriptableObject
{
   
    [System.Serializable]
    public class DialogueResponse
    {
        public string text;       // Текст ответа игрока
        public DialogueNode nextNode; // Следующая реплика
        public bool isLocked;     // Нужен ли квест для разблокировки
    }

    public DialogueNode startNode; // Стартовая реплика диалога
}