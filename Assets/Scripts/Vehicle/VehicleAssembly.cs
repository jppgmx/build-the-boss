using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class VehicleAssembly : MonoBehaviour
{
    private Rigidbody2D body;

    public int TotalCost { get; private set; }
    public float TotalMass { get; private set; }
    public float MaxHealth { get; private set; }

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Recalculate();
    }

    public bool Recalculate()
    {
        VehiclePart[] parts =
            GetComponentsInChildren<VehiclePart>();

        int cost = 0;
        float mass = 0f;
        float health = 0f;

        foreach (VehiclePart part in parts)
        {
            VehiclePartDefinition definition = part.Definition;

            if (definition == null)
            {
                Debug.LogError(
                    $"Peça {part.name} sem definição.",
                    part
                );

                return false;
            }

            cost += definition.Cost;
            mass += definition.Mass;
            health += definition.HealthBonus;
        }

        if (mass <= 0f)
        {
            Debug.LogError("Máquina sem massa válida.");
            return false;
        }

        TotalCost = cost;
        TotalMass = mass;
        MaxHealth = health;

        body.useAutoMass = false;
        body.mass = TotalMass;

        RecalculateCenterOfMass(parts);

        Debug.Log(
            $"Custo: {TotalCost} | " +
            $"Massa: {TotalMass} | " +
            $"Vida máxima: {MaxHealth}"
        );

        return true;
    }

    private void RecalculateCenterOfMass(
        VehiclePart[] parts)
    {
        Vector2 weightedPosition = Vector2.zero;
        float totalMass = 0f;

        foreach (VehiclePart part in parts)
        {
            if (part == null || part.Definition == null)
                continue;

            float mass = part.Definition.Mass;

            Vector3 localPosition =
                transform.InverseTransformPoint(
                    part.transform.position
                );

            weightedPosition +=
                (Vector2)localPosition * mass;

            totalMass += mass;
        }

        if (totalMass > 0f)
        {
            body.centerOfMass =
                weightedPosition / totalMass;
        }
    }
}