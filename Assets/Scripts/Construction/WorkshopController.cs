using System.Collections.Generic;
using System.Text;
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
    [SerializeField] private TMP_Text partInfoText;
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
        if (pointAction == null || pointAction.action == null ||
            placeAction == null || placeAction.action == null ||
            removeAction == null || removeAction.action == null ||
            rotateAction == null || rotateAction.action == null)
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
        if (pointAction != null && pointAction.action != null)
            pointAction.action.Disable();

        if (placeAction != null && placeAction.action != null)
            placeAction.action.Disable();

        if (removeAction != null && removeAction.action != null)
            removeAction.action.Disable();

        if (rotateAction != null && rotateAction.action != null)
            rotateAction.action.Disable();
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

        statusText.SetText("Rotação: {0}°", selectedRotation * 90);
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
        budgetText.SetText(
            "<b>Créditos:</b> {0} / {1}",
            grid.RemainingBudget,
            grid.Budget
        );

        selectedPartText.text = selectedPart != null
            ? $"<b>Selecionado:</b> {selectedPart.DisplayName}"
            : "Nenhuma peça selecionada";

        RefreshPartInfo();
    }

    private void RefreshPartInfo()
    {
        if (partInfoText == null)
            return;

        if (selectedPart == null)
        {
            partInfoText.text = "Selecione uma peça no catálogo para ver seus detalhes.";
            return;
        }

        StringBuilder sb = new StringBuilder();

        string category = GetCategoryLabel(selectedPart.PartType);
        sb.Append($"<size=26><b>{selectedPart.DisplayName}</b></size>  ");
        sb.AppendLine($"<size=19><color=#DBEAFE>[{category}]</color></size>");

        bool affordable = grid == null || selectedPart.Cost <= grid.RemainingBudget;
        string costValue = affordable
            ? $"{selectedPart.Cost}"
            : $"<color=#FCA5A5>{selectedPart.Cost}</color>";

        sb.AppendLine(
            $"<b>Custo:</b> {costValue}   |   <b>Vida:</b> +{selectedPart.HealthBonus:0.#}   |   <b>Massa:</b> {selectedPart.Mass:0.#}"
        );

        if (!string.IsNullOrWhiteSpace(selectedPart.Description))
        {
            sb.AppendLine();
            sb.AppendLine(selectedPart.Description);
        }

        bool hasRules =
            selectedPart.CanRotate ||
            selectedPart.AttachOnlyInFacingDirection ||
            selectedPart.IsTerminalAttachment;

        if (hasRules)
        {
            sb.AppendLine();

            if (selectedPart.CanRotate)
                sb.AppendLine("• Rotacionável (tecla R)");

            if (selectedPart.AttachOnlyInFacingDirection)
                sb.AppendLine("• Exige bloco normal na direção apontada");

            if (selectedPart.IsTerminalAttachment)
                sb.AppendLine("• Peça terminal (não sustenta outras peças)");
        }

        partInfoText.text = sb.ToString().TrimEnd();
    }

    private static string GetCategoryLabel(VehiclePartType partType)
    {
        return partType switch
        {
            VehiclePartType.Cabin => "Núcleo",
            VehiclePartType.Structure => "Estrutura",
            VehiclePartType.Armor => "Defesa",
            VehiclePartType.Wheel => "Mobilidade",
            VehiclePartType.Thruster => "Mobilidade",
            VehiclePartType.Cannon => "Arma",
            VehiclePartType.MachineGun => "Arma",
            VehiclePartType.Laser => "Arma",
            _ => "Módulo"
        };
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