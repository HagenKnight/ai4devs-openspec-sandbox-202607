using System.Text.RegularExpressions;

namespace LprValidation;

/// <summary>
/// Validaciones de formato para matrículas (placas) de vehículos colombianos.
/// </summary>
public partial class LprValidation
{
    // Formato: 3 letras mayúsculas A-Z + 2 dígitos + un 6º carácter opcional (dígito o letra A-Z).
    // El grupo "last" captura ese sexto carácter opcional que determina el tipo de vehículo.
    [GeneratedRegex("^[A-Z]{3}[0-9]{2}(?<last>[0-9A-Z])?$")]
    private static partial Regex PlateRegex();

    /// <summary>
    /// Valida el formato de una matrícula colombiana y determina el tipo de vehículo.
    /// </summary>
    /// <param name="licensePlate">Matrícula a validar.</param>
    /// <returns>
    /// Un <see cref="ValidLicense"/> con <see cref="ValidLicense.IsValid"/> y el
    /// <see cref="ValidLicense.VehicleType"/> correspondiente.
    /// </returns>
    public ValidLicense ValidatePlateFormat(string? licensePlate)
    {
        if (string.IsNullOrEmpty(licensePlate))
        {
            return new ValidLicense { IsValid = false, VehicleType = VehicleType.None };
        }

        Match match = PlateRegex().Match(licensePlate);
        if (!match.Success)
        {
            return new ValidLicense { IsValid = false, VehicleType = VehicleType.None };
        }

        Group lastChar = match.Groups["last"];
        VehicleType vehicleType = lastChar.Success && char.IsDigit(lastChar.Value[0])
            ? VehicleType.Car
            : VehicleType.Motorcycle;

        return new ValidLicense { IsValid = true, VehicleType = vehicleType };
    }
}
