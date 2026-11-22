using UnityEngine;

public static class BattleSession
{
    public static VehicleGrid Grid { get; private set; }

    public static void SetGrid(VehicleGrid grid)
    {
        Grid = grid;
    }

    public static void Clear()
    {
        Grid = null;
    }

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        Clear();
    }
}