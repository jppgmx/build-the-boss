using UnityEngine;

public class VehiclePart : MonoBehaviour
{
    [SerializeField] private VehiclePartDefinition definition;

    public VehiclePartDefinition Definition => definition;
}
