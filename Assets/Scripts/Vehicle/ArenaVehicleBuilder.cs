using System.Collections.Generic;

using UnityEngine;

public class ArenaVehicleBuilder : MonoBehaviour
{
    [SerializeField] private Transform componentsRoot;

    [SerializeField] private VehiclePart[] partPrefabs;

    [SerializeField] private float cellSize = 1f;

    private void Awake()
    {
        VehicleGrid grid = BattleSession.Grid;

        if (grid == null)
            return;

        Build(grid);
    }

    private VehiclePart FindPrefab(VehiclePartDefinition definition)
    {
        foreach (VehiclePart prefab in partPrefabs)
        {
            if (prefab != null && prefab.Definition == definition)
                return prefab;
        }

        return null;
    }

    private void Build(VehicleGrid grid)
    {
        var modules = new List<(Vector2Int position, VehiclePart prefab)>();

        // Localizar todos os prefabs necessários.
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
                        $"Prefab não encontrado: {definition.name}"
                    );

                    return;
                }

                modules.Add((position, prefab));
            }
        }

        // Remover a montagem provisória da Arena.
        foreach (Transform child in componentsRoot)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        // Construir a máquina escolhida pelo jogador.
        foreach (var module in modules)
        {
            VehiclePart instance = Instantiate(
                module.prefab,
                componentsRoot
            );

            Vector2Int offset =
                module.position - grid.CabinPosition;

            instance.transform.localPosition = new Vector3(
                offset.x * cellSize,
                offset.y * cellSize,
                0f
            );

            instance.transform.localRotation = Quaternion.Euler(
                0f,
                0f,
                grid.GetRotationSteps(module.position) * 90f
            );
        }
    }
}