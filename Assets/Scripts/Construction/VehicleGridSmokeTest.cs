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

        grid.TryPlace(new Vector2Int(4, 2), structure, out _);
        grid.TryPlace(new Vector2Int(5, 2), structure, out _);
        grid.TryPlace(new Vector2Int(5, 3), structure, out _);

        TestConnectivity(grid);

        // Remove a peça que conecta a estrutura à cabine.
        grid.TryRemove(new Vector2Int(4, 2), out _);

        TestConnectivity(grid);

        // Restaura a conexão.
        grid.TryPlace(new Vector2Int(4, 2), structure, out _);

        TestConnectivity(grid);
    }

    private static void TestConnectivity(VehicleGrid grid)
    {
        if (grid.TryValidateConnectivity(out var error))
        {
            Debug.Log("Montagem conectada.");
        }
        else
        {
            Debug.LogWarning(error);
        }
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

    private static void TestRemove(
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