using System;
using System.Collections.Generic;

class Paciente
{
    public string Cedula { get; set; }
    public string Nombre { get; set; }
    public int Edad { get; set; }
    public string Telefono { get; set; }

    public Paciente(string cedula, string nombre, int edad, string telefono)
    {
        Cedula = cedula;
        Nombre = nombre;
        Edad = edad;
        Telefono = telefono;
    }
}

class Turno
{
    public int Codigo { get; set; }
    public Paciente Paciente { get; set; }
    public string Medico { get; set; }
    public string Especialidad { get; set; }
    public string Fecha { get; set; }
    public string Hora { get; set; }

    public Turno(int codigo, Paciente paciente, string medico, string especialidad, string fecha, string hora)
    {
        Codigo = codigo;
        Paciente = paciente;
        Medico = medico;
        Especialidad = especialidad;
        Fecha = fecha;
        Hora = hora;
    }

    public void MostrarTurno()
    {
        Console.WriteLine("\n----------------------------------");
        Console.WriteLine("Codigo del turno: " + Codigo);
        Console.WriteLine("Cedula del paciente: " + Paciente.Cedula);
        Console.WriteLine("Nombre del paciente: " + Paciente.Nombre);
        Console.WriteLine("Edad: " + Paciente.Edad);
        Console.WriteLine("Telefono: " + Paciente.Telefono);
        Console.WriteLine("Medico: " + Medico);
        Console.WriteLine("Especialidad: " + Especialidad);
        Console.WriteLine("Fecha: " + Fecha);
        Console.WriteLine("Hora: " + Hora);
        Console.WriteLine("----------------------------------");
    }
}

class Program
{
    static List<Turno> turnos = new List<Turno>();

    static void Main()
    {
        int opcion;

        do
        {
            Console.WriteLine("\n====================================");
            Console.WriteLine(" SISTEMA DE AGENDA DE TURNOS CLINICA ");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Registrar nuevo turno");
            Console.WriteLine("2. Mostrar todos los turnos");
            Console.WriteLine("3. Buscar turno por cedula");
            Console.WriteLine("4. Eliminar turno");
            Console.WriteLine("5. Reporte general");
            Console.WriteLine("6. Salir");
            Console.Write("Seleccione una opcion: ");

            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    RegistrarTurno();
                    break;
                case 2:
                    MostrarTurnos();
                    break;
                case 3:
                    BuscarPorCedula();
                    break;
                case 4:
                    EliminarTurno();
                    break;
                case 5:
                    ReporteGeneral();
                    break;
                case 6:
                    Console.WriteLine("Saliendo del sistema...");
                    break;
                default:
                    Console.WriteLine("Opcion incorrecta. Intente nuevamente.");
                    break;
            }

        } while (opcion != 6);
    }

    static void RegistrarTurno()
    {
        Console.WriteLine("\n=== REGISTRO DE TURNO MEDICO ===");

        Console.Write("Ingrese codigo del turno: ");
        int codigo = int.Parse(Console.ReadLine());

        Console.Write("Ingrese cedula del paciente: ");
        string cedula = Console.ReadLine();

        Console.Write("Ingrese nombre del paciente: ");
        string nombre = Console.ReadLine();

        Console.Write("Ingrese edad del paciente: ");
        int edad = int.Parse(Console.ReadLine());

        Console.Write("Ingrese telefono del paciente: ");
        string telefono = Console.ReadLine();

        Console.Write("Ingrese nombre del medico: ");
        string medico = Console.ReadLine();

        Console.Write("Ingrese especialidad: ");
        string especialidad = Console.ReadLine();

        Console.Write("Ingrese fecha del turno (dd/mm/aaaa): ");
        string fecha = Console.ReadLine();

        Console.Write("Ingrese hora del turno: ");
        string hora = Console.ReadLine();

        Paciente paciente = new Paciente(cedula, nombre, edad, telefono);
        Turno turno = new Turno(codigo, paciente, medico, especialidad, fecha, hora);

        turnos.Add(turno);

        Console.WriteLine("\nTurno registrado correctamente.");
    }

    static void MostrarTurnos()
    {
        Console.WriteLine("\n=== LISTA DE TURNOS REGISTRADOS ===");

        if (turnos.Count == 0)
        {
            Console.WriteLine("No existen turnos registrados.");
        }
        else
        {
            foreach (Turno turno in turnos)
            {
                turno.MostrarTurno();
            }
        }
    }

    static void BuscarPorCedula()
    {
        Console.WriteLine("\n=== BUSCAR TURNO POR CEDULA ===");
        Console.Write("Ingrese la cedula del paciente: ");
        string cedula = Console.ReadLine();

        bool encontrado = false;

        foreach (Turno turno in turnos)
        {
            if (turno.Paciente.Cedula == cedula)
            {
                turno.MostrarTurno();
                encontrado = true;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("No se encontro ningun turno con esa cedula.");
        }
    }

    static void EliminarTurno()
    {
        Console.WriteLine("\n=== ELIMINAR TURNO ===");
        Console.Write("Ingrese el codigo del turno a eliminar: ");
        int codigo = int.Parse(Console.ReadLine());

        Turno turnoEliminar = null;

        foreach (Turno turno in turnos)
        {
            if (turno.Codigo == codigo)
            {
                turnoEliminar = turno;
                break;
            }
        }

        if (turnoEliminar != null)
        {
            turnos.Remove(turnoEliminar);
            Console.WriteLine("Turno eliminado correctamente.");
        }
        else
        {
            Console.WriteLine("No se encontro ningun turno con ese codigo.");
        }
    }

    static void ReporteGeneral()
    {
        Console.WriteLine("\n=== REPORTE GENERAL ===");
        Console.WriteLine("Total de turnos registrados: " + turnos.Count);

        if (turnos.Count > 0)
        {
            Console.WriteLine("El sistema contiene informacion de pacientes, medicos, especialidades, fechas y horas.");
        }
        else
        {
            Console.WriteLine("No existen turnos almacenados en el sistema.");
        }
    }
}
