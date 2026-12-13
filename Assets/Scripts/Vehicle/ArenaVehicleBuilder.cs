using System.Collections.Generic;

using UnityEngine;

public class ArenaVehicleBuilder : MonoBehaviour
{
    [SerializeField] private Transform componentsRoot;

    [SerializeField] private VehiclePart[] partPrefabs;

    [SerializeField, Min(0.01f)] private float cellSize = 1f;

    public bool BuildSucceeded { get; private set; }

    private void Awake()
    {
        BuildSucceeded = false;
        VehicleGrid grid = BattleSession.Grid;

        // Abrir Arena diretamente no Editor continua permitido para testes.
        if (grid == null)
            return;

        BuildSucceeded = Build(grid);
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

    private bool Build(VehicleGrid grid)
    {
        if (grid == null || componentsRoot == null ||
            partPrefabs == null || cellSize <= 0f)
        {
            Debug.LogError(
                "ArenaVehicleBuilder: referências ou escala inválidas.",
                this
            );
            return false;
        }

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

                    return false;
                }

                modules.Add((position, prefab));
            }
        }

        if (modules.Count == 0)
        {
            Debug.LogError("ArenaVehicleBuilder: montagem vazia.", this);
            return false;
        }

        // Remover a montagem provisória somente após validar todos os prefabs.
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

            instance.transform.SetLocalPositionAndRotation(
                new Vector3(
                    offset.x * cellSize,
                    offset.y * cellSize,
                    0f
                ),
                Quaternion.Euler(
                    0f,
                    0f,
                    grid.GetRotationSteps(module.position) * 90f
                )
            );
        }

        return true;
    }
}