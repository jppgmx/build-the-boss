using UnityEngine;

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

    private VehicleGrid grid;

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
}