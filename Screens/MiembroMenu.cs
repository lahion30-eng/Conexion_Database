using Spectre.Console;
using GYM.Services;
using GYM.Models;

namespace GYM.Screens
{
    public class MiembroMenu
    {
        private readonly MiembroService _service;

        public MiembroMenu(MiembroService service)
        {
            _service = service;
        }

        public void MostrarMenu()
        {
            bool salir = false;

            while (!salir)
            {
                var opcion = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                    .Title("Gestión de Miembros")
                    .AddChoices("Registrar", "Listar", "Buscar", "Actualizar Teléfono", "Eliminar", "Salir")
                );

                switch (opcion)
                {
                    case "Registrar":
                        Registrar();
                        break;
                    case "Listar":
                        Listar();
                        break;
                    case "Buscar":
                        Buscar();
                        break;
                    case "Actualizar Teléfono":
                        Actualizar();
                        break;
                    case "Eliminar":
                        Eliminar();
                        break;
                    case "Salir":
                        salir = true;
                        break;
                }
            }
        }

        private void Registrar()
        {
            var nombre = AnsiConsole.Ask<string>("Nombre completo:");
            var cedula = AnsiConsole.Ask<string>("Cédula:");
            var telefono = AnsiConsole.Ask<string>("Teléfono:");

            _service.CrearMiembro(new Miembro
            {
                NombreCompleto = nombre,
                Cedula = cedula,
                Telefono = telefono
            });
        }

        
        
        private void Listar()
{
    var miembros = _service.ListarMiembros();

    var tabla = new Table();

    tabla.Border = TableBorder.Rounded;
    tabla.AddColumn("[yellow]Nombre Completo[/]");
    tabla.AddColumn("[blue]Cédula[/]");
    tabla.AddColumn("[green]Teléfono[/]");

    foreach (var m in miembros)
    {
        tabla.AddRow(
            m.NombreCompleto,
            m.Cedula,
            m.Telefono
        );
    }

    AnsiConsole.Write(tabla);
}

        private void Buscar()
        {
            var cedula = AnsiConsole.Ask<string>("Cédula:");
            var m = _service.ObtenerMiembro(cedula);

            if (m != null)
                AnsiConsole.WriteLine($"{m.NombreCompleto} - {m.Telefono}");
            else
                AnsiConsole.WriteLine("No encontrado");
        }

        private void Actualizar()
        {
            var cedula = AnsiConsole.Ask<string>("Cédula:");
            var telefono = AnsiConsole.Ask<string>("Nuevo teléfono:");

            _service.ModificarTelefono(cedula, telefono);
        }

        private void Eliminar()
        {
            var cedula = AnsiConsole.Ask<string>("Cédula:");
            _service.EliminarMiembro(cedula);
        }
    }
}