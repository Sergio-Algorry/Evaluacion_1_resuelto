using Evaluacion_1.Back;

Persona persona = new Persona()
{
   Id = 1,
   DNI = "123456",  
   Nombre = "Juan"
};

Alumno alumno = new Alumno()
{
    Id = 1,
    DNI = "127896",
    Nombre = "Pepe",
    Materia = "Matemáticas"
};

Empleado empleado = new Empleado()
{
    Id = 1,
    DNI = "789564",
    Nombre = "Jose",
    CUIL = "20-12345678-9"
};

ClaseGenerica<Persona> claseGenerica = new ClaseGenerica<Persona>();
claseGenerica.MostrarInformacion(persona);

ClaseGenerica<Alumno> claseGenericaAlumno = new ClaseGenerica<Alumno>();
claseGenericaAlumno.MostrarInformacion(alumno);

ClaseGenerica<Empleado> claseGenericaEmpleado = new ClaseGenerica<Empleado>();
claseGenericaEmpleado.MostrarInformacion(empleado);

persona.MostrarInformacion();

alumno.MostrarInformacion();

empleado.MostrarInformacion();


