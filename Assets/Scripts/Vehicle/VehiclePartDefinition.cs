using UnityEngine;

[CreateAssetMenu(
    fileName = "NewVehiclePart",
    menuName = "Build the Boss/Vehicle Part"
)]
public class VehiclePartDefinition : ScriptableObject
{
    [SerializeField] private string displayName;
    [SerializeField] private VehiclePartType partType;
    [SerializeField, TextArea(2, 4)] private string description;

    [Header("Attributes")]
    [SerializeField, Min(0)] private int cost;
    [SerializeField, Min(0.01f)] private float mass = 1f;
    [SerializeField, Min(0)] private float healthBonus;
    [SerializeField] private bool canRotate;
    [SerializeField] private bool isTerminalAttachment;
    [SerializeField] private bool attachOnlyInFacingDirection;

    public string DisplayName => displayName;
    public VehiclePartType PartType => partType;
    public string Description => description;
    public int Cost => cost;
    public float Mass => mass;
    public float HealthBonus => healthBonus;
    public bool CanRotate => canRotate;
    public bool IsTerminalAttachment => isTerminalAttachment;
    public bool AttachOnlyInFacingDirection => attachOnlyInFacingDirection;
    public bool CanSupportOtherParts => !isTerminalAttachment;
}