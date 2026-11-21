using System;
using System.Collections.Generic;

using UnityEngine;

public class VehicleGrid
{
    private readonly Dictionary<Vector2Int, VehiclePartDefinition>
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
        if (width <= 0 || height <= 0 || budget < 0)
            throw new ArgumentOutOfRangeException();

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

        parts.Add(CabinPosition, cabin);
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

    public bool TryGetPart(
        Vector2Int position,
        out VehiclePartDefinition part)
    {
        return parts.TryGetValue(position, out part);
    }

    public bool TryPlace(
        Vector2Int position,
        VehiclePartDefinition part,
        out string error)
    {
        error = string.Empty;

        if (part == null)
        {
            error = "Peça inválida.";
            return false;
        }

        if (part.PartType == VehiclePartType.Cabin)
        {
            error = "A máquina já possui uma cabine.";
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

        parts.Add(position, part);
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

        if (!parts.TryGetValue(position, out var part))
        {
            error = "Célula vazia.";
            return false;
        }

        parts.Remove(position);
        TotalCost -= part.Cost;

        return true;
    }
}