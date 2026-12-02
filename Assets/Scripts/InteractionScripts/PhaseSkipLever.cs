using UnityEngine;
using System;

public class PhaseSkipLever : MonoBehaviour, IUsesInputManager
{
    private IInputManager _InputManager;
    [SerializeField] private RatKing ratKingScript;

    public Sprite downSprite;
    private SpriteRenderer mySprite;

    void Awake()
    {
        mySprite = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        if (ratKingScript == null)
        {
            throw new ArgumentException("Rat King script is not assigned to the lever");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Collided with lever: "+other);
        if (other.CompareTag("Player"))
        {
            _InputManager.SetObjectInteractable((IUsesInputManager) this);
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        Debug.Log("Collided with lever: "+other);
        if (other.CompareTag("Player"))
        {
            _InputManager.SetObjectNonInteractable((IUsesInputManager) this);
        }
    }

    public void SetInputManagerDependency(IInputManager InputManager)
    {
        _InputManager = InputManager;
    }

    public void OnInteraction()
    {
        ratKingScript.SetPhase(2);
        mySprite.sprite = downSprite;
    }
}