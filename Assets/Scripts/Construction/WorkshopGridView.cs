using UnityEngine;

public class WorkshopGridView : MonoBehaviour
{
    [Header("Grid")]
    [SerializeField] private GameObject cellPrefab;
    [SerializeField] private Transform cellsRoot;
    [SerializeField] private Transform partsRoot;
    [SerializeField] private float cellSize = 1f;

    [Header("Available Prefabs")]
    [SerializeField] private VehiclePart[] partPrefabs;

    public Vector3 CellToLocal(
        VehicleGrid grid,
        Vector2Int position)
    {
        Vector2Int offset = position - grid.CabinPosition;

        return new Vector3(
            offset.x * cellSize,
            offset.y * cellSize,
            0f
        );
    }

    public void DrawCells(VehicleGrid grid)
    {
        ClearChildren(cellsRoot);

        for (int x = 0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                Vector2Int position = new Vector2Int(x, y);

                GameObject cell = Instantiate(
                    cellPrefab,
                    cellsRoot
                );

                cell.name = $"Cell_{x}_{y}";

                cell.transform.localPosition =
                    CellToLocal(grid, position);

                cell.transform.localScale = new Vector3(
                    cellSize * 0.94f,
                    cellSize * 0.94f,
                    1f
                );
            }
        }
    }

    public void RefreshParts(VehicleGrid grid)
    {
        ClearChildren(partsRoot);

        for (int x = 0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                Vector2Int position = new Vector2Int(x, y);

                if (!grid.TryGetPart(position, out var definition))
                    continue;

                VehiclePart prefab = FindPrefab(definition);

                if (prefab == null)
                {
                    Debug.LogError(
                        $"Prefab não encontrado: {definition.DisplayName}"
                    );

                    continue;
                }

                VehiclePart instance = Instantiate(
                    prefab,
                    partsRoot
                );
                
                instance.transform.SetLocalPositionAndRotation(
                    CellToLocal(grid, position),
                    Quaternion.identity
                );

                instance.transform.localScale *= cellSize * 0.85f;

                foreach (Collider2D collider in
                    instance.GetComponentsInChildren<Collider2D>())
                {
                    collider.enabled = false;
                }
            }
        }
    }

    private VehiclePart FindPrefab(
        VehiclePartDefinition definition)
    {
        foreach (VehiclePart prefab in partPrefabs)
        {
            if (prefab != null && prefab.Definition == definition)
                return prefab;
        }

        return null;
    }

    private void ClearChildren(Transform root)
    {
        foreach (Transform child in root)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
    }
}