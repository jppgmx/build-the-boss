
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InstructionsPopup : MonoBehaviour
{
    [SerializeField]
    private GameObject overlay;

    [SerializeField]
    private Image uiImage;

    public bool IsOpen =>
        overlay != null && overlay.activeInHierarchy;

    private void Awake()
    {
        Close();
    }

    private void Update()
    {
        if (IsOpen &&
            Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Close();
        }
    }

    public void Open()
    {
        if (overlay != null)
            overlay.SetActive(true);
        if (uiImage != null)
            uiImage.enabled = true;
    }

    public void Close()
    {
        if (overlay != null)
            overlay.SetActive(false);
        if (uiImage != null)
            uiImage.enabled = false;
    }
}
