namespace LprValidation;

/// <summary>
/// Resultado de validar el formato de una matrícula.
/// </summary>
public sealed class ValidLicense
{
    /// <summary>Indica si la matrícula cumple con el formato válido.</summary>
    public bool IsValid { get; init; }

    /// <summary>Tipo de vehículo asociado a la matrícula.</summary>
    public VehicleType VehicleType { get; init; }
}
