using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;  // Синглтон для доступа из других скриптов

    [Header("UI Elements")]
    public GameObject dialoguePanel;        // Главная панель диалога
    public TextMeshProUGUI speakerText;    // TMP-поле для имени
    public TextMeshProUGUI dialogueText;   // TMP-поле для реплики
    public Transform responsesContainer;    // Контейнер для кнопок ответов
    public GameObject responseButtonPrefab; // Префаб кнопки ответа

    [Header("Settings")]
    public float textSpeed = 0.05f;         // Скорость печати текста

    private DialogueContainer _currentDialogue; // Текущий диалог (ScriptableObject)
    private DialogueNode _currentNode;         // Текущий узел диалога
    private bool _isTyping;                   // Идёт ли анимация текста

    private void Awake()
    {
        // Инициализируем синглтон
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);  // Чтобы менеджер не уничтожался между сценами
        }
        else
        {
            Destroy(gameObject);
        }

        dialoguePanel.SetActive(false);     // Скрываем панель при старте
    }

    // Запуск диалога (вызывается из NPCInteraction)
    public void StartDialogue(DialogueContainer dialogue)
    {
        _currentDialogue = dialogue;
        _currentNode = dialogue.startNode;  // Начинаем с первого узла
        dialoguePanel.SetActive(true);      // Показываем панель
        UpdateDialogueUI();                // Обновляем интерфейс
    }

    // Обновление текста и кнопок
    private void UpdateDialogueUI()
    {
        speakerText.text = _currentNode.speakerName;
        StartCoroutine(TypeText(_currentNode.text)); // Печатаем текст

        // Очищаем старые кнопки
        foreach (Transform child in responsesContainer)
            Destroy(child.gameObject);

        // Создаем кнопки для ответов
        for (int i = 0; i < _currentNode.responses.Length; i++)
        {
            if (!_currentNode.responses[i].isAvailable) continue;

            GameObject buttonObj = Instantiate(responseButtonPrefab, responsesContainer);
            buttonObj.GetComponentInChildren<Text>().text = _currentNode.responses[i].text;

            // Назначаем действие при нажатии
            int index = i; // Важно для замыкания
            buttonObj.GetComponent<Button>().onClick.AddListener(() => SelectResponse(index));
        }
    }

    // Анимация печати текста
    private IEnumerator TypeText(string text)
    {
        _isTyping = true;
        dialogueText.text = "";

        foreach (char letter in text.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(textSpeed);
        }

        _isTyping = false;
    }

    // Обработка выбора ответа
    public void SelectResponse(int index)
    {
        if (_isTyping) return; // Нельзя пропустить анимацию

        // Запускаем события узла (если есть)
        foreach (var e in _currentNode.events)
        {
            Debug.Log($"Событие: {e.eventType} -> {e.eventData}");
            // Здесь можно добавить логику (например, старт квеста)
        }

        // Переходим к следующему узлу
        _currentNode = _currentNode.responses[index].nextNode;

        if (_currentNode == null)
            EndDialogue(); // Если узлов нет — завершаем диалог
        else
            UpdateDialogueUI(); // Иначе обновляем UI
    }

    // Завершение диалога
    public void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        Debug.Log("Диалог окончен!");
    }

    // Пропуск анимации текста по клику
    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && _isTyping)
        {
            StopAllCoroutines();
            dialogueText.text = _currentNode.text;
            _isTyping = false;
        }
    }
}