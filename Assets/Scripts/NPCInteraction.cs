using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))] 
public class NPCInteraction : MonoBehaviour
{
    [Header("Диалог")]
    public DialogueContainer dialogueData;  
    [Header("Настройки")]
    public KeyCode interactKey = KeyCode.E;
    public float interactionRadius = 2f;
    
    [Header("Визуал")]
    public GameObject interactHint; // Префаб подсказки "Нажмите E"
    public Transform hintPosition; // Куда поместить подсказку (опционально)

    [Header("События")]
    public UnityEvent onInteraction; // Событие при взаимодействии

    private bool _canInteract;
    private GameObject _currentHint;

    private void Awake()
    {
        // Настройка коллайдера
        var collider = GetComponent<Collider2D>();
        collider.isTrigger = true;
        
        if (collider is CircleCollider2D circle)
            circle.radius = interactionRadius;
    }

    private void Update()
    {
        if (_canInteract && Input.GetKeyDown(interactKey))
            {
                DialogueManager.Instance.StartDialogue(dialogueData);
                DisableHint();
            }       
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _canInteract = true;
            ShowHint();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _canInteract = false;
            DisableHint();
        }
    }

    private void ShowHint()
    {
        if (interactHint == null) return;
        
        _currentHint = Instantiate(interactHint, 
            hintPosition ? hintPosition.position : transform.position, 
            Quaternion.identity);
    }

    private void DisableHint()
    {
        if (_currentHint != null)
            Destroy(_currentHint);
    }
}