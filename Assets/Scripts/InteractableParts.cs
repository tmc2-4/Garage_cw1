using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InteractableParts : MonoBehaviour
{
    public string partName; [TextArea(3, 10)]
    public string partDescription;

    [Header("Hover Vehicle Components")]
    [SerializeField] private Color highlightColor = new Color(0f, 0.85f, 1f);
    [SerializeField] private float highlightIntensity = 0.3f;



    private static Transform inspectionCamPos;
    private static Vector3 originalCamPos;
    private static Quaternion originalCamRot;
    private static bool hasStoredCamera = false;

    private static InteractableParts activeInspectedPart;
    private bool isThisPartBeingInspected = false;
    public float rotationSpeed = 5f;

    private static FirstPersonController cachedController;

    private Renderer partRenderer;
    private Color originalEmission;

    void Awake()
    {
        partRenderer = GetComponentInChildren<Renderer>();
        if (partRenderer != null)
        {
            originalEmission = partRenderer.material.GetColor("_EmissionColor");
        }
    }

    void Update()
    {
        if (isThisPartBeingInspected && Input.GetMouseButton(0))

        {
            float mouseX = Input.GetAxis("Mouse X") * rotationSpeed;
            float mouseY = Input.GetAxis("Mouse Y") * rotationSpeed;
            transform.Rotate(Vector3.up, -mouseX, Space.World);
            transform.Rotate(Vector3.right, mouseY, Space.World);
        }
    }

    void Start()
    {
  
        if(inspectionCamPos == null)
        {
            GameObject camObj = GameObject.Find("InspectionCameraPos");
            if (camObj != null) inspectionCamPos = camObj.transform;
        }

        if (cachedController == null)
        {
            cachedController = FindFirstObjectByType<FirstPersonController>();
        }
    }

    public void SetHovered(bool hovered)
    {
        SetHighlight(hovered);
    }

        void SetHighlight(bool active)
        {
            if (partRenderer == null) return;

            Material mat = partRenderer.material;
            Debug.Log($"Setting highlight for {partName} to {active}");
        
            if (active)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", highlightColor * highlightIntensity);
            }
            else
            {
                mat.SetColor("_EmissionColor", originalEmission);
            }
        }

    public void InspectingPart()
    {

        SetHighlight(false);
        Debug.Log($"Inspecting {partName}: {partDescription}");

        

        if (activeInspectedPart != null)
        {
            activeInspectedPart.isThisPartBeingInspected = false;
        }

        activeInspectedPart = this;
        isThisPartBeingInspected = true;

        
        if (inspectionCamPos != null && Camera.main != null && !hasStoredCamera)
        {
            originalCamPos = Camera.main.transform.position;
            originalCamRot = Camera.main.transform.rotation;
            hasStoredCamera = true;
        }

        if (inspectionCamPos != null && Camera.main != null)
        {
            Camera.main.transform.position = inspectionCamPos.position;
            Camera.main.transform.rotation = inspectionCamPos.rotation;
        }

        FirstPersonController.isInspecting = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (cachedController == null)
            cachedController = FindFirstObjectByType<FirstPersonController>();

        if (cachedController != null) 
        {
            cachedController.OpenInspectionPanel(GetComponentInChildren<Collider>());
        }
    }

    public static void RestoreCamera()
    {
        if (hasStoredCamera && Camera.main != null)
        {
            Camera.main.transform.position = originalCamPos;
            Camera.main.transform.rotation = originalCamRot;
            hasStoredCamera = false;
        }

        if (activeInspectedPart !=null)
        {
            activeInspectedPart.SetHighlight(false);
            activeInspectedPart.isThisPartBeingInspected = false;
            activeInspectedPart = null;
        }


        if (cachedController == null)
            cachedController = FindFirstObjectByType<FirstPersonController>();

        if (cachedController != null)
        {
            cachedController.CloseInspectionPanel(false);
        }
    }
}

