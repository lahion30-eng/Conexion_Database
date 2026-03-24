using GYM.Database;
using GYM.Repository;
using GYM.Services;
using GYM.Screens;

class Program
{
    static void Main()
    {
        var db = new MiembroDb();
        db.Inicializar();

        var repo = new MiembroRepository(db);
        var service = new MiembroService(repo);
        var menu = new MiembroMenu(service);

        menu.MostrarMenu();
    }
}