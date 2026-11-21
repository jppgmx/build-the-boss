using UnityEngine;

public class VehicleGridSmokeTest : MonoBehaviour
{
    [SerializeField]
    private VehiclePartDefinition cabin;

    [SerializeField]
    private VehiclePartDefinition structure;

    private void Start()
    {
        var grid = new VehicleGrid(7, 5, 100, cabin);

        TestPlacement(grid, new Vector2Int(2, 2));
        TestPlacement(grid, new Vector2Int(4, 2));

        // Tentativa de ocupar uma célula preenchida
        TestPlacement(grid, new Vector2Int(3, 2));

        // Tentativa de construir fora da grade
        TestPlacement(grid, new Vector2Int(8, 2));

        Debug.Log($"Peças: {grid.PartCount}");
        Debug.Log($"Custo: {grid.TotalCost}");
        Debug.Log($"Saldo: {grid.RemainingBudget}");

        TestRemove(grid, new Vector2Int(3, 2));
        TestRemove(grid, new Vector2Int(2, 2));

        Debug.Log($"Peças: {grid.PartCount}");
        Debug.Log($"Custo: {grid.TotalCost}");
        Debug.Log($"Saldo: {grid.RemainingBudget}");
    }

    private void TestPlacement(
        VehicleGrid grid,
        Vector2Int position)
    {
        if (grid.TryPlace(position, structure, out var error))
        {
            Debug.Log($"Peça posicionada em {position}");
        }
        else
        {
            Debug.LogWarning(error);
        }
    }

    private void TestRemove(
        VehicleGrid grid,
        Vector2Int position)
    {
        if (grid.TryRemove(position, out var error))
        {
            Debug.Log($"Peça removida em {position}");
        }
        else
        {
            Debug.LogWarning(error);
        }
    }
}