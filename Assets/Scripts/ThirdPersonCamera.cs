using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private Transform cameraTarget;
    [SerializeField] private Transform cameraTransform;

    [Header("Cursor Customizado / Mira")]
    [SerializeField] private Image cursorUIImage;
    [SerializeField] private Sprite crosshairSprite;
    [SerializeField] private Sprite pointerSprite;
    [SerializeField] private Vector2 pointerHotspot = new Vector2(12f, -12f);

    [Header("Configurações de Rotação")]
    [SerializeField] private float mouseSensitivity = 15f;
    [SerializeField] private float minVerticalAngle = -40f;
    [SerializeField] private float maxVerticalAngle = 70f;

    [Header("Limites de Zoom (Scroll)")]
    [SerializeField] private float zoomSpeed = 0.05f;
    [SerializeField] private float zoomSmoothness = 12f;
    [SerializeField] private float minZoomDistance = 1.2f;
    [SerializeField] private float maxZoomDistance = 6.0f;

    [Header("Colisão com Chão e Paredes")]
    [SerializeField] private float cameraRadius = 0.45f;

    private Vector2 lookInput;
    private float cameraPitch = 0f;
    private float targetZoomDistance = 3.5f;
    private float currentZoomDistance = 3.5f;
    private bool isCursorUnlocked = false;
    private Collider[] playerColliders;

    void Start()
    {
        playerColliders = GetComponentsInChildren<Collider>();

        if (cameraTransform != null && cameraTransform.TryGetComponent(out Camera cam))
        {
            cam.nearClipPlane = 0.01f;
        }

        SetCursorState(false);
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }

    public void OnZoom(InputAction.CallbackContext context)
    {
        if (isCursorUnlocked) return;

        float scrollValue = context.ReadValue<float>();
        targetZoomDistance -= scrollValue * zoomSpeed;
        targetZoomDistance = Mathf.Clamp(targetZoomDistance, minZoomDistance, maxZoomDistance);
    }

    public void OnToggleCursor(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            isCursorUnlocked = !isCursorUnlocked;
            SetCursorState(isCursorUnlocked);
        }
    }

    private void SetCursorState(bool unlocked)
    {
        Cursor.visible = false;
        Cursor.lockState = unlocked ? CursorLockMode.None : CursorLockMode.Locked;

        if (cursorUIImage != null)
        {
            cursorUIImage.sprite = unlocked ? pointerSprite : crosshairSprite;
            if (!unlocked)
            {
                cursorUIImage.rectTransform.anchoredPosition = Vector2.zero;
            }
        }
    }

    void Update()
    {
        if (isCursorUnlocked && cursorUIImage != null && Mouse.current != null)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            cursorUIImage.transform.position = mousePos + pointerHotspot;
        }
    }

    void LateUpdate()
    {
        if (cameraTarget == null || cameraTransform == null) return;

        if (!isCursorUnlocked)
        {
            float mouseX = lookInput.x * mouseSensitivity * Time.deltaTime;
            float mouseY = lookInput.y * mouseSensitivity * Time.deltaTime;

            transform.Rotate(Vector3.up * mouseX);

            cameraPitch -= mouseY;
            cameraPitch = Mathf.Clamp(cameraPitch, minVerticalAngle, maxVerticalAngle);
            cameraTarget.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
        }

        currentZoomDistance = Mathf.Lerp(currentZoomDistance, targetZoomDistance, Time.deltaTime * zoomSmoothness);

        Vector3 pivotPos = cameraTarget.position;
        Vector3 backwardDir = -cameraTarget.forward;
        float safeDistance = currentZoomDistance;

        RaycastHit[] hits = Physics.SphereCastAll(pivotPos, cameraRadius, backwardDir, currentZoomDistance, ~0, QueryTriggerInteraction.Ignore);
        foreach (RaycastHit hit in hits)
        {
            if (IsPlayerCollider(hit.collider)) continue;
            if (hit.distance < safeDistance)
            {
                safeDistance = Mathf.Max(hit.distance - 0.1f, 0.35f);
            }
        }

        Vector3 candidatePos = pivotPos + backwardDir * safeDistance;
        while (safeDistance > 0.35f && IsTouchingWorld(candidatePos))
        {
            safeDistance -= 0.05f;
            candidatePos = pivotPos + backwardDir * safeDistance;
        }

        cameraTransform.position = candidatePos;
        cameraTransform.rotation = cameraTarget.rotation;
    }

    private bool IsTouchingWorld(Vector3 pos)
    {
        Collider[] overlaps = Physics.OverlapSphere(pos, cameraRadius, ~0, QueryTriggerInteraction.Ignore);
        foreach (Collider col in overlaps)
        {
            if (!IsPlayerCollider(col)) return true;
        }
        return false;
    }

    private bool IsPlayerCollider(Collider col)
    {
        if (playerColliders == null) return false;
        foreach (Collider playerCol in playerColliders)
        {
            if (col == playerCol) return true;
        }
        return false;
    }
}
