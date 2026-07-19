namespace LprValidation;

/// <summary>
/// Tipo de vehículo derivado del formato de una matrícula colombiana.
/// </summary>
public enum VehicleType
{
    /// <summary>La matrícula no es válida.</summary>
    None,

    /// <summary>Automóvil: la matrícula termina en un sexto carácter numérico.</summary>
    Car,

    /// <summary>Motocicleta: la matrícula no tiene sexto carácter o este es una letra.</summary>
    Motorcycle
}
