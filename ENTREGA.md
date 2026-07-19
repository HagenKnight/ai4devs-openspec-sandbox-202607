# 1. Evidencia de instalación de OpenSpec

```bash
D:\Development Projects\L1DR-AI\ai4devs-openspec-sandbox-202607>openspec --version
1.6.0

D:\Development Projects\L1DR-AI\ai4devs-openspec-sandbox-202607>tree openspec
Listado de rutas de carpetas para el volumen Projects
El número de serie del volumen es 00000185 6C1A:CA49
D:\DEVELOPMENT PROJECTS\L1DR-AI\AI4DEVS-OPENSPEC-SANDBOX-202607\OPENSPEC
├───changes
│   └───archive
└───specs
```

# 2. Plantilla de registro

### *Micro-tarea:*
Crear un método para validar el formato de matrícula para automóvil y motocicleta de Colombia

### Pilar 1 — Herramienta:
 
 Cursor.  Selección por familiaridad, IDE disponible para elaborar el prompt.

### Pilar 2 — Contexto:

¿Qué información estás aportando? (lenguaje, framework, restricciones, ejemplos…)

- Lenguaje base C#, .Net 10
- Ejemplos de matrículas válidas: AAA000, ZZZ999, AAA99, AAA99G
- Uso de regular expression apropiados para la función.
- Uso de notación CamelCase

 ¿Hay algo del contexto que has decidido omitir conscientemente?
- No le di proyecto base para Visual Studio ni gitignore

### Pilar 3 — Prompt:

¿Cómo lo estructuras? (estilo, formato de salida, ejemplos…)
 
 ```bash
1. CONTEXT
   Code a method located at @LprValidation.cs class called ValidatePlateFormat, Pascal case format.
2. TASK
    Implements the validation of a colombian license plate given on a parameter called licensePlate that returns a response called ValidLicense compose by two properties: a boolean property called IsValid and enumType prop called VehicleType. 
    A valid license must comply the following rules:
    * String size from 5 to 6 characters
    * Begin with three uppercase letters from A to Z, excluding accented characters and letter Ñ. 
    * Continue with two numbers from 0 to 9.
    * If the last character is a number from 0 to 9, the VehicleType is Car
    * If the last character is a letter from A to Z or doesn't exists, the VehicleType is a Motorcycle
       
3. SUCCESS CRITERIA
    Perform tests given by the following list, where licenseplate is the parameter to test, IsValid and VehicleType belongs to ValideLicense object response

    licensePlate    |   IsValid     |   VehicleType
    RT234           |   false       |   None
    RT23            |   false       |   None
    RÑ23            |   false       |   None
    2RT3            |   false       |   None
    ABÓ123          |   false       |   None
    AB$123          |   false       |   None
    ABÔ123          |   false       |   None
    abc234          |   false       |   None
    ABC234          |   true        |   Car
    ABC23           |   true        |   Motorbike
    ABC23T          |   true        |   Motorbike

4. RESTRICTIONS
    none

5. CONTEXT

6. EXIT FORMAT
   Create a PR named 'feat/GG-LicenseValidator', describe the used files and actions performed"

7. CHECKPOINTS
   Ask before perform any code change.
 ```

*Resultado:* 

Funcionó a la primera a pesar que no existía proyecto (contexto de código base); el agente tuvo que gastar tokens para armar el andamio del proyecto (Solution and project). Cursor realizó las preguntas en los momentos que tenía ambigüedad, por ejemplo, el nombre de variables que se esperaba usar.

El agente lanzó una lista de pasos a ejecutar
``` bash
Crear rama feat/GG-LicenseValidator
Crear solución, librería y proyecto de tests
Implementar LprValidation.cs
Escribir los 11 casos de prueba xUnit
Ejecutar dotnet test y verificar
Commit local en la rama
```

Mejoras para volverlo hacer:
- Verificar que los nombres de variables que estoy ingresando se mantengan coherentes en el prompt, lanzó una ambigüedad con el uso de Motorbike en lugar de Motorbike.
- Al agente se le indico crear solo crear el branch. Apareció como opción cargar el commit pues la validación humana es esencial y esperada (curación de resultado).
- Adjunto decisiones que lanzó Cursor:

``` bash
Nota sobre decisiones

* Elegiste el enum Motorcycle (texto de las reglas); la tabla de éxito usaba la etiqueta "Motorbike", pero mapeé esos casos a VehicleType.Motorcycle en los tests.
* Se usó .slnx (formato de solución por defecto de .NET 10) en lugar de .sln.
```

# 3. 3 observaciones de la exploración

- No existe archivo ```project.md```; se revisa documentación de Fission-AI y menciona que el archivo migra a ```config.yaml```
- Carpeta \commands contiene los archivos que requiere el flujo de trabajo propuesto por OpenSpec, inluyendo el opsx-update.
- La carpeta \archive hace parte del contenido de \changes, supongo que para mantener la coherencia entre lo que se hizo nuevo y lo que se guarda para que el uso de la ventana de tokens sea más eficiente.