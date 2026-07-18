using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Windows;
using static UnityEngine.GraphicsBuffer;

public class PlayerMovement : MonoBehaviour
{
    #region Variables
    [SerializeField] private bool unlockHead;
    [SerializeField] private float speed;
    [SerializeField] private float maxSpeed;
    [SerializeField] private float friction;
    //[SerializeField, Range(0,1)] private float acceleration;

    [SerializeField] private bool yInvert = false;
    [SerializeField, Min(0)] private Vector2 InputSensitivity;
    [SerializeField, Min(0)] private float SensitivityDampener;
    [SerializeField] private float cameraSpeed;
    [SerializeField] private Vector2 lookLimit;

    [SerializeField] private GameObject camera;

    private EventManager eventManager;
    private float moveDirection;
    private Vector2 cameraDelta;
    private Vector3 targetAngle;
    private bool cameraBodySync = true;
    private Rigidbody rb;
    #endregion

    #region Unity Methods
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        eventManager = GameController.instance.eventManager;

        if(eventManager != null)
        {
            eventManager.Subscribe(EventType.PlayerMove, MoveInput);
            eventManager.Subscribe(EventType.CameraLook, CameraInput);
            eventManager.Subscribe(EventType.UnlockHead, UnlockHead);
        }

        targetAngle = camera.transform.localEulerAngles;
        rb = GetComponent<Rigidbody>();
    }

    private void OnDestroy()
    {
        if (eventManager != null)
        {
            eventManager.Unsubscribe(EventType.PlayerMove, MoveInput);
            eventManager.Unsubscribe(EventType.CameraLook, CameraInput);
            eventManager.Unsubscribe(EventType.UnlockHead, UnlockHead);
        }
    }

    private void Update()
    {
        Movement();
        Camera();
    }
    #endregion

    #region Event Methods
    private void MoveInput(object target)
    {
        if(target is float val)
        {
            moveDirection = val;
        }   
    }

    private void CameraInput(object target)
    {
        if (target is Vector2 vector)
        {
            cameraDelta = vector;
        }
    }

    private void UnlockHead(object target)
    {
        if(target is bool unlockHead)
        {
            this.unlockHead = unlockHead;
        }
    }
    #endregion

    #region Methods
    private void Movement()
    {
        Vector2 forwardVector = new Vector2(transform.forward.x, transform.forward.z).normalized;

        Vector2 moveVector = forwardVector * moveDirection * speed * Time.deltaTime;

        rb.AddForce(new Vector3(moveVector.x, 0, moveVector.y), ForceMode.Impulse);

        // Clamp Speed
        if (Mathf.Abs(rb.linearVelocity.magnitude) > maxSpeed) rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;

        if (moveDirection == 0)
        {
            Vector3 vel = rb.linearVelocity;
            Vector2 horizontal = new Vector2(vel.x, vel.z);

            horizontal = Vector2.MoveTowards(horizontal, Vector2.zero, friction * Time.deltaTime);

            rb.linearVelocity = new Vector3(horizontal.x, vel.y, horizontal.y);
        }
    }

    private void Camera()
    {
        float invertValue = yInvert ? 1f : -1f;

        float xInput = cameraDelta.x * InputSensitivity.x * SensitivityDampener;
        float yInput = cameraDelta.y * InputSensitivity.y * SensitivityDampener * invertValue;

        CalculateCameraRotation(xInput, yInput);

        SlerpCamera();
    }

    private void CalculateCameraRotation(float xInput, float yInput)
    {
        // Vertical Camera Rotation
        targetAngle.x += yInput;
        targetAngle.x = Mathf.Clamp(targetAngle.x, -lookLimit.y, lookLimit.y);

        // Horizontal Camera Rotation Input
        targetAngle.y = AngleAddition(targetAngle.y, xInput);

        if (unlockHead)
        {
            // Head is unlocked from body

            // Horizontal Camera Rotation
            targetAngle.y = AngleClamp(targetAngle.y, transform.rotation.eulerAngles.y, lookLimit.x);

            cameraBodySync = (Quaternion.Angle(transform.rotation, Quaternion.Euler(targetAngle)) == 0) ? true : false;
        }
        else
        {
            // Head is locked to body
            if (!cameraBodySync)
            {
                targetAngle = transform.rotation.eulerAngles;
            }
            else
            {
                // Horizontal Body Rotation
                transform.rotation = Quaternion.Euler(0f, targetAngle.y, 0f);
            }
        }
    }

    private void SlerpCamera()
    {
        // Convert To Quaternion Units
        Quaternion targetRotation = Quaternion.Euler(targetAngle);

        // Apply to camera rotation using a Slerp
        camera.transform.rotation = Quaternion.Slerp(camera.transform.rotation, targetRotation, cameraSpeed * Time.deltaTime);

        // Reevaluate if the camera is synced with the body if the camera was originally not synced
        if(!cameraBodySync) cameraBodySync = (Quaternion.Angle(transform.rotation, Quaternion.Euler(targetAngle)) == 0) ? true : false;
    }

    private float AngleAddition(float angle, float addValue)
    {
        float initalAddition = angle + addValue;

        if (initalAddition < 0f)
        {
            return initalAddition + 360f;
        }
        else if(initalAddition > 360f)
        {
            return initalAddition - 360f;
        }
        return initalAddition;
    }

    private float AngleClamp(float angle, float center, float range)
    {
        float min, max;

        // Find min and max bounds

        if (center - range < 0f) min = (center - range) + 360;
        else min = center - range;

        if (center + range > 360f) max = (center + range) - 360;
        else max = center + range;

        float minDist = Mathf.Abs(Mathf.DeltaAngle(angle, min));
        float maxDist = Mathf.Abs(Mathf.DeltaAngle(angle, max));
        float centerDist = Mathf.Abs(Mathf.DeltaAngle(angle, center));

        const float epsilon = 0.001f;

        if (Mathf.Abs((minDist + maxDist) - (range * 2f)) < epsilon && centerDist <= range)
        {
            // Inside Range
            return angle;
            
        }
        return minDist < maxDist ? min : max;
    }
    #endregion
}