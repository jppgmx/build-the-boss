using UnityEngine;
using UnityEngine.InputSystem;

public class WorkshopController : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private int width = 7;
    [SerializeField] private int height = 5;
    [SerializeField] private int budget = 100;

    [Header("Parts")]
    [SerializeField] private VehiclePartDefinition cabin;
    [SerializeField] private VehiclePartDefinition structure;

    [Header("View")]
    [SerializeField] private WorkshopGridView view;

    [Header("Input")]
    [SerializeField] private Camera workshopCamera;

    [SerializeField] private InputActionReference pointAction;
    [SerializeField] private InputActionReference placeAction;
    [SerializeField] private InputActionReference removeAction;

    private VehicleGrid grid;

    private void OnEnable()
    {
        pointAction.action.Enable();
        placeAction.action.Enable();
        removeAction.action.Enable();
    }

    private void OnDisable()
    {
        pointAction.action.Disable();
        placeAction.action.Disable();
        removeAction.action.Disable();
    }

    private void Start()
    {
        grid = new VehicleGrid(
            width,
            height,
            budget,
            cabin
        );

        // Montagem provisória para teste visual.
        grid.TryPlace(
            new Vector2Int(2, 2), structure, out _
        );

        grid.TryPlace(
            new Vector2Int(4, 2), structure, out _
        );

        view.DrawCells(grid);
        view.RefreshParts(grid);
    }

    private void Update()
    {
        if (grid == null)
            return;

        bool place = placeAction.action.WasPressedThisFrame();
        bool remove = removeAction.action.WasPressedThisFrame();

        if (!place && !remove)
            return;

        Vector2 mousePosition =
            pointAction.action.ReadValue<Vector2>();

        if (!view.TryScreenToCell(
            workshopCamera,
            mousePosition,
            grid,
            out Vector2Int position))
            return;

        if (place)
            PlacePart(position);
        else if (remove)
            RemovePart(position);
    }

    private void PlacePart(Vector2Int position)
    {
        if (!grid.TryPlace(position, structure, out string error))
        {
            Debug.LogWarning(error);
            return;
        }

        view.RefreshParts(grid);

        Debug.Log($"Orçamento restante: {grid.RemainingBudget}");
    }

    private void RemovePart(Vector2Int position)
    {
        if (!grid.TryRemove(position, out string error))
        {
            Debug.LogWarning(error);
            return;
        }

        view.RefreshParts(grid);

        Debug.Log($"Orçamento restante: {grid.RemainingBudget}");
    }
}