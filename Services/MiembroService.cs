using GYM.Models;
using GYM.Repository;

namespace GYM.Services
{
    public class MiembroService
    {
        private readonly MiembroRepository _repository;

        public MiembroService(MiembroRepository repository)
        {
            _repository = repository;
        }

        public void CrearMiembro(Miembro miembro)
        {
            _repository.RegistrarMiembro(miembro);
        }

        public List<Miembro> ListarMiembros()
        {
            return _repository.ObtenerMiembros();
        }

        public Miembro ObtenerMiembro(string cedula)
        {
            return _repository.BuscarPorCedula(cedula);
        }

        public void ModificarTelefono(string cedula, string telefono)
        {
            _repository.ActualizarTelefono(cedula, telefono);
        }

        public void EliminarMiembro(string cedula)
        {
            _repository.EliminarMiembro(cedula);
        }
    }
}