using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WorkshopController : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private int width = 7;
    [SerializeField] private int height = 5;
    [SerializeField] private int budget = 100;

    [Header("Initial Parts")]
    [SerializeField] private VehiclePartDefinition cabin;
    [SerializeField] private VehiclePartDefinition structure;
    [SerializeField] private VehiclePartDefinition wheel;
    [SerializeField] private VehiclePartDefinition weapon;

    [Header("View")]
    [SerializeField] private WorkshopGridView view;

    [Header("Input")]
    [SerializeField] private Camera workshopCamera;

    [Header("Interface")]
    [SerializeField] private TMP_Text budgetText;
    [SerializeField] private TMP_Text selectedPartText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private GraphicRaycaster uiRaycaster;

    [Header("Instructions")]
    [SerializeField] private InstructionsPopup instructionsPopup;

    [Header("Controls")]
    [SerializeField] private InputActionReference pointAction;
    [SerializeField] private InputActionReference placeAction;
    [SerializeField] private InputActionReference removeAction;
    [SerializeField] private InputActionReference rotateAction;

    [Header("Scenes")]
    [SerializeField] private string mainMenuScene = "MainMenu";

    private readonly List<RaycastResult> uiResults =
        new List<RaycastResult>();
    private VehicleGrid grid;
    private VehiclePartDefinition selectedPart;
    private int selectedRotation;

    private void OnEnable()
    {
        if (pointAction?.action == null ||
            placeAction?.action == null ||
            removeAction?.action == null ||
            rotateAction?.action == null)
        {
            Debug.LogError(
                "WorkshopController: configure todas as Input Actions.",
                this
            );
            enabled = false;
            return;
        }

        pointAction.action.Enable();
        placeAction.action.Enable();
        removeAction.action.Enable();
        rotateAction.action.Enable();
    }

    private void OnDisable()
    {
        pointAction?.action?.Disable();
        placeAction?.action?.Disable();
        removeAction?.action?.Disable();
        rotateAction?.action?.Disable();
    }

    private void Start()
    {
        if (view == null || workshopCamera == null ||
            cabin == null || structure == null ||
            budgetText == null || selectedPartText == null ||
            statusText == null)
        {
            Debug.LogError(
                "WorkshopController: referências obrigatórias ausentes.",
                this
            );
            enabled = false;
            return;
        }

        grid = BattleSession.Grid;

        if (grid == null)
        {
            grid = new VehicleGrid(
                width,
                height,
                budget,
                cabin
            );

            grid.TryPlace(
                new Vector2Int(2, 2),
                structure,
                out _
            );

            grid.TryPlace(
                new Vector2Int(4, 2),
                weapon,
                out _
            );

            grid.TryPlace(
                new Vector2Int(2, 1),
                wheel,
                out _
            );

            grid.TryPlace(
                new Vector2Int(4, 1),
                wheel,
                out _
            );
        }

        view.DrawCells(grid);
        view.RefreshParts(grid);

        SelectPart(structure);
    }

    private void Update()
    {
        if (grid == null)
            return;

        if (instructionsPopup != null && instructionsPopup.IsOpen)
        {
            view.HidePreview();
            return;
        }

        if (rotateAction.action.WasPressedThisFrame())
            RotateSelected();

        Vector2 mousePosition =
            pointAction.action.ReadValue<Vector2>();

        if (IsPointerOverUI(mousePosition) ||
            !view.TryScreenToCell(
                workshopCamera,
                mousePosition,
                grid,
                out Vector2Int position))
        {
            view.HidePreview();
            return;
        }

        bool place = placeAction.action.WasPressedThisFrame();

        bool remove = removeAction.action.WasPressedThisFrame();

        if (place)
            PlacePart(position);
        else if (remove)
            RemovePart(position);

        if (selectedPart == null)
        {
            view.HidePreview();
            return;
        }

        bool valid = grid.CanPlace(
            position,
            selectedPart,
            out _
        );

        view.ShowPreview(
            grid,
            position,
            selectedPart,
            selectedRotation,
            valid
        );
    }

    public void SelectPart(VehiclePartDefinition part)
    {
        if (part == null)
            return;

        selectedPart = part;
        selectedRotation = 0;

        RefreshUI();
    }

    public void StartBattle()
    {
        if (!grid.TryValidateConnectivity(out string error))
        {
            statusText.text = error;
            return;
        }

        BattleSession.SetGrid(grid);

        SceneManager.LoadScene("Arena");
    }

    public void ReturnToMainMenu()
    {
        BattleSession.Clear();
        Time.timeScale = 1f;

        string targetScene = string.IsNullOrWhiteSpace(mainMenuScene)
            ? "MainMenu"
            : mainMenuScene;

        SceneManager.LoadScene(targetScene);
    }

    private void RotateSelected()
    {
        if (selectedPart == null || !selectedPart.CanRotate)
            return;

        selectedRotation = (selectedRotation + 1) % 4;

        statusText.text =
            $"Rotação: {selectedRotation * 90}°";
    }

    private void PlacePart(Vector2Int position)
    {
        if (selectedPart == null)
            return;

        if (!grid.TryPlace(
            position,
            selectedPart,
            selectedRotation,
            out string error))
        {
            statusText.text = error;
            return;
        }

        view.RefreshParts(grid);
        RefreshUI();

        statusText.text = "Peça posicionada.";
    }

    private void RemovePart(Vector2Int position)
    {
        if (!grid.TryRemove(position, out string error))
        {
            statusText.text = error;
            return;
        }

        view.RefreshParts(grid);
        RefreshUI();

        statusText.text = "Peça removida.";
    }

    private void RefreshUI()
    {
        budgetText.text =
            $"Créditos: {grid.RemainingBudget} / {grid.Budget}";

        selectedPartText.text = selectedPart != null
            ? $"Selecionado: {selectedPart.DisplayName}"
            : "Nenhuma peça selecionada";
    }

    private bool IsPointerOverUI(Vector2 screenPosition)
    {
        if (EventSystem.current == null || uiRaycaster == null)
            return false;

        PointerEventData pointer = new PointerEventData(
            EventSystem.current
        );

        pointer.position = screenPosition;

        uiResults.Clear();

        uiRaycaster.Raycast(pointer, uiResults);

        return uiResults.Count > 0;
    }
}