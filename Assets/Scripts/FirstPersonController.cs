using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class FirstPersonController : MonoBehaviour
{
    public float speed = 2.0f;
    public float maxSpeed = 4.0f;
    public float acc = 2.0f;
    public float dec = 0.4f;
    public float mouseSensitivity = 150.0f;

    [Header("Camera")]
    public Transform playerCamera;
    public Transform raycastCamera;
   
    [Header("UI Prompts")]
    public GameObject promptObject;
    public TMP_Text promptText;
    public GameObject crosshairObject;
    public GameObject inspectionPanel;

    public TMP_Text inspectionTitleText;
    public TMP_Text inspectionSpecText;
    public TMP_Text inspectionHintText;


    public Animator legoAnimator;

    private Transform inspectionCameraPosRef;
    private float verticalRotation = 0f;

    private CharacterController controller;

    private InteractableParts currentHoveredPart;

    public static bool isInspecting = false;

   

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        controller = GetComponent<CharacterController>();

        GameObject camPosObj = GameObject.Find("InspectionCameraPos");
        if (camPosObj != null)
        {
            inspectionCameraPosRef = camPosObj.transform;
        }

        if (promptObject != null) promptObject.SetActive(false);
        if (inspectionPanel != null) inspectionPanel.SetActive(false);
    }

    void Update()
    {
        if (isInspecting)
        {
            ClearHoveredPart();
            if (promptObject != null) promptObject.SetActive(false);

            GameObject camObj = GameObject.Find("InspectionCameraPos");
            if (camObj != null && Camera.main != null && playerCamera != null)
            {
                playerCamera.position = camObj.transform.position;
                playerCamera.rotation = camObj.transform.rotation;
            }


            if (Input.GetKeyDown(KeyCode.Escape))
            {
                ExitInspection();
            }
            return;

        }



        float moveX = 0f;
        float moveZ = 0f;

        if (Input.GetKey("w")) moveZ += 1f;
        if (Input.GetKey("s")) moveZ -= 1f;
        if (Input.GetKey("a")) moveX -= 1f;
        if (Input.GetKey("d")) moveX += 1f;

        bool isMoving = moveX != 0f || moveZ != 0f;
        if (legoAnimator != null)
        {
            legoAnimator.SetBool("isMoving", isMoving);
        }

        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        if (move.sqrMagnitude > 1f)
        {
            move.Normalize();
        }

        if (controller != null)
        {
            controller.Move(move * speed * Time.deltaTime);

            Vector3 gravity = new Vector3(0, -9.81f, 0);
            controller.Move(gravity * Time.deltaTime);
        }

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -90.0f, 90.0f);

        if (playerCamera != null)
        {
            playerCamera.localRotation = Quaternion.Euler(verticalRotation, 0.0f, 0.0f);
        }

        transform.Rotate(0, mouseX, 0);

        UpdatePrompt();

        if (Input.GetKeyDown(KeyCode.F) && raycastCamera != null)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 10f))
            {

                InteractableParts interactable = hit.collider.GetComponentInParent<InteractableParts>();
                if (interactable != null)
                {

                    ClearHoveredPart();
                    interactable.InspectingPart();
                }
            }
        }
    }


    void ClearHoveredPart()
    {
         if (currentHoveredPart != null)
         {
             currentHoveredPart.SetHovered(false);
             currentHoveredPart = null;
         }
     }
    


    void UpdatePrompt()
    {
        if (promptObject == null || Camera.main == null) return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 10f))
        {
            InteractableParts interactable = hit.collider.GetComponentInParent<InteractableParts>();
            if (interactable != null)
            {

                if (currentHoveredPart != interactable)
                {
                   ClearHoveredPart();
                   currentHoveredPart = interactable;
                   currentHoveredPart.SetHovered(true);
                }

                promptObject.SetActive(true);
                if (promptText != null)
                {
                    promptText.text = $"Press F to inspect {interactable.partName}";
                }
                return;

            }

        }

        ClearHoveredPart();
        promptObject.SetActive(false);
    }


    public void OpenInspectionPanel(Collider hitCollider)
    {
        if (inspectionPanel == null) return;

        InteractableParts part = hitCollider != null
            ? hitCollider.GetComponentInParent<InteractableParts>()
            : null; 
        if (inspectionTitleText != null) 
            inspectionTitleText.text = part != null ? part.partName : "Part";

        if (inspectionSpecText != null)
            inspectionSpecText.text = part != null ? part.partDescription : "";

        if (inspectionHintText != null)
            inspectionHintText.text = "Press ESC to exit.";

        if (promptObject != null)
            promptObject.SetActive(false);

        inspectionPanel.SetActive(true);
    }

    public void CloseInspectionPanel(bool stillAimingAtInspectable = false)
    { 
        if (inspectionPanel != null)
            inspectionPanel.SetActive(false);

        if (promptObject != null)
            promptObject.SetActive(stillAimingAtInspectable);
    }

    void ExitInspection()
    {
        ClearHoveredPart();
        isInspecting = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (inspectionPanel != null)
        {
            inspectionPanel.SetActive(false);
        }

        InteractableParts.RestoreCamera();
    }
}
    