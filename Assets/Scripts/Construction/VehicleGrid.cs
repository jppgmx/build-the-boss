using System;
using System.Collections.Generic;

using UnityEngine;

public class VehicleGrid
{
    private sealed class VehiclePartData
    {
        private VehiclePartDefinition definition;
        private int rotation;

        public VehiclePartData(VehiclePartDefinition definition)
        {
            this.definition = definition;
            rotation = 0;
        }

        public VehiclePartDefinition Definition => definition;
        public int Rotation => rotation;
        public bool TryRotate(int rotation, out string error)
        {
            error = string.Empty;

            if (definition == null)
            {
                error = "Peça inválida.";
                return false;
            }

            if (!definition.CanRotate)
            {
                error = "Esta peça não pode ser rotacionada.";
                return false;
            }

            this.rotation = ((rotation % 4) + 4) % 4;

            return true;
        }
    }
    private static readonly Vector2Int[] Directions =
    {
        Vector2Int.right,
        Vector2Int.left,
        Vector2Int.up,
        Vector2Int.down
    };

    private readonly Dictionary<Vector2Int, VehiclePartData>
        parts = new();

    public int Width { get; }
    public int Height { get; }
    public int Budget { get; }

    public int TotalCost { get; private set; }
    public int RemainingBudget => Budget - TotalCost;
    public int PartCount => parts.Count;

    public Vector2Int CabinPosition { get; }

    public VehicleGrid(
        int width,
        int height,
        int budget,
        VehiclePartDefinition cabin)
    {
        if (width <= 0)
            throw new ArgumentOutOfRangeException(nameof(width), "A largura da grade deve ser positiva.");

        if (height <= 0)
            throw new ArgumentOutOfRangeException(nameof(height), "A altura da grade deve ser positiva.");

        if (budget < 0)
            throw new ArgumentOutOfRangeException(nameof(budget), "O orçamento não pode ser negativo.");

        if (cabin == null ||
            cabin.PartType != VehiclePartType.Cabin ||
            cabin.Cost > budget)
        {
            throw new ArgumentException("Cabine inválida.");
        }

        Width = width;
        Height = height;
        Budget = budget;

        CabinPosition = new Vector2Int(
            width / 2,
            height / 2
        );

        parts.Add(CabinPosition, new VehiclePartData(cabin));
        TotalCost = cabin.Cost;
    }

    public bool IsInside(Vector2Int position)
    {
        return position.x >= 0 &&
               position.x < Width &&
               position.y >= 0 &&
               position.y < Height;
    }

    public bool IsOccupied(Vector2Int position)
    {
        return parts.ContainsKey(position);
    }

    public bool CanPlace(
        Vector2Int position,
        VehiclePartDefinition part,
        out string error)
    {
        if (part == null)
        {
            error = "Peça inválida.";
            return false;
        }

        if (part.PartType == VehiclePartType.Cabin)
        {
            error = "A cabine já está posicionada.";
            return false;
        }

        if (!IsInside(position))
        {
            error = "Posição fora da grade.";
            return false;
        }

        if (IsOccupied(position))
        {
            error = "Célula ocupada.";
            return false;
        }

        if (part.Cost > RemainingBudget)
        {
            error = "Créditos insuficientes.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    public bool TryGetPart(
        Vector2Int position,
        out VehiclePartDefinition part)
    {
        bool result = parts.TryGetValue(position, out var partData);
        part = result ? partData.Definition : null;
        return result;
    }

    public bool TryPlace(
    Vector2Int position,
    VehiclePartDefinition part,
    out string error)
    {
        return TryPlace(position, part, 0, out error);
    }

    public bool TryPlace(
        Vector2Int position,
        VehiclePartDefinition part,
        int rotation,
        out string error)
    {
        if (!CanPlace(position, part, out error))
            return false;

        parts.Add(position, new VehiclePartData(part));
        if(part.CanRotate)
            parts[position].TryRotate(rotation, out error);

        TotalCost += part.Cost;

        return true;
    }

    public bool TryRemove(
        Vector2Int position,
        out string error)
    {
        error = string.Empty;

        if (position == CabinPosition)
        {
            error = "A cabine não pode ser removida.";
            return false;
        }

        if (!parts.TryGetValue(position, out var partData))
        {
            error = "Célula vazia.";
            return false;
        }

        parts.Remove(position);
        TotalCost -= partData.Definition.Cost;

        return true;
    }

    public bool TryValidateConnectivity(out string error)
    {
        error = string.Empty;

        var visited = new HashSet<Vector2Int>();
        var queue = new Queue<Vector2Int>();

        visited.Add(CabinPosition);

        if (parts.TryGetValue(CabinPosition, out var cabinData) &&
            cabinData.Definition != null &&
            cabinData.Definition.CanSupportOtherParts)
        {
            queue.Enqueue(CabinPosition);
        }

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();

            foreach (Vector2Int direction in Directions)
            {
                Vector2Int neighbor = current + direction;

                if (!parts.TryGetValue(neighbor, out var neighborData))
                    continue;

                if (visited.Contains(neighbor))
                    continue;

                // Peças como o propulsor só se conectam pelo bloco na direção
                // para a qual estão apontando (lado de encaixe mostrado na preview).
                if (neighborData.Definition != null &&
                    neighborData.Definition.AttachOnlyInFacingDirection)
                {
                    Vector2Int requiredSupport =
                        neighbor + RotationToDirection(neighborData.Rotation);

                    if (requiredSupport != current)
                        continue;
                }

                visited.Add(neighbor);

                // Apenas blocos normais (cabine, estrutura, blindagem e armas)
                // propagam conexão; rodas e propulsores são peças terminais.
                if (neighborData.Definition != null &&
                    neighborData.Definition.CanSupportOtherParts)
                {
                    queue.Enqueue(neighbor);
                }
            }
        }

        if (visited.Count != parts.Count)
        {
            bool hasInvalidDirectionalAttachment = false;
            bool hasInvalidTerminalConnection = false;

            foreach (var entry in parts)
            {
                if (visited.Contains(entry.Key))
                    continue;

                if (entry.Value.Definition != null &&
                    entry.Value.Definition.AttachOnlyInFacingDirection)
                {
                    Vector2Int requiredSupport =
                        entry.Key + RotationToDirection(entry.Value.Rotation);

                    if (!parts.TryGetValue(requiredSupport, out var supportData) ||
                        supportData.Definition == null ||
                        !supportData.Definition.CanSupportOtherParts ||
                        HasVisitedNeighbor(entry.Key, visited))
                    {
                        hasInvalidDirectionalAttachment = true;
                        break;
                    }
                }

                foreach (Vector2Int direction in Directions)
                {
                    Vector2Int neighbor = entry.Key + direction;

                    if (!parts.TryGetValue(neighbor, out var neighborData))
                        continue;

                    if (visited.Contains(neighbor) &&
                        neighborData.Definition != null &&
                        !neighborData.Definition.CanSupportOtherParts)
                    {
                        hasInvalidTerminalConnection = true;
                        break;
                    }
                }
            }

            if (hasInvalidDirectionalAttachment)
            {
                error = "A direção do propulsor deve apontar para um bloco normal conectado (cabine, estrutura, blindagem ou arma).";
                return false;
            }

            if (hasInvalidTerminalConnection)
            {
                error = "Rodas e propulsores só podem se conectar a blocos normais (cabine, estrutura, blindagem ou armas).";
                return false;
            }

            int disconnected = parts.Count - visited.Count;

            error = disconnected == 1
                ? "Existe 1 peça desconectada."
                : $"Existem {disconnected} peças desconectadas.";

            return false;
        }

        return true;
    }

    private static bool HasVisitedNeighbor(
        Vector2Int position,
        HashSet<Vector2Int> visited)
    {
        foreach (Vector2Int direction in Directions)
        {
            if (visited.Contains(position + direction))
                return true;
        }

        return false;
    }

    private static Vector2Int RotationToDirection(int rotationSteps)
    {
        int normalized = ((rotationSteps % 4) + 4) % 4;

        return normalized switch
        {
            0 => Vector2Int.right,
            1 => Vector2Int.up,
            2 => Vector2Int.left,
            _ => Vector2Int.down
        };
    }

    public int GetRotationSteps(Vector2Int position)
    {
        return parts.TryGetValue(position, out var partData)
            ? partData.Rotation
            : 0;
    }


}