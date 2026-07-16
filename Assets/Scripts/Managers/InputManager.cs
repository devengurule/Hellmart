using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private EventManager eventManager;
    private PlayerInput playerInput;
    private InputAction inputAction;


    private void Start()
    {
        if(GameController.instance.eventManager != null) eventManager = GameController.instance.eventManager;
        playerInput = GetComponent<PlayerInput>();

        if (playerInput != null)
        {
            playerInput.actions["UnlockHead"].started += OnUnlockHeadStart;
            playerInput.actions["UnlockHead"].canceled += OnUnlockHeadCanceled;
        }
    }

    private void OnDestroy()
    {
        if (playerInput != null)
        {
            playerInput.actions["UnlockHead"].started -= OnUnlockHeadStart;
            playerInput.actions["UnlockHead"].canceled -= OnUnlockHeadCanceled;
        }
    }

    private void OnMove(InputValue value)
    {
        Vector2 vector = value.Get<Vector2>().normalized;
        eventManager.Publish(EventType.PlayerMove, vector);
    }

    private void OnLook(InputValue value)
    {
        Vector2 vector = value.Get<Vector2>();
        eventManager.Publish(EventType.CameraLook, vector);
    }

    private void OnBodyLock(InputValue value)
    {
        eventManager.Publish(EventType.BodyLock);
    }

    private void OnUnlockHeadStart(InputAction.CallbackContext ctx)
    {
        eventManager.Publish(EventType.UnlockHead, true);
    }
    private void OnUnlockHeadCanceled(InputAction.CallbackContext ctx)
    {
        eventManager.Publish(EventType.UnlockHead, false);
    }
}
