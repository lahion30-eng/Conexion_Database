using GYM.Models;
using GYM.Database;
using System.Data.SQLite;

namespace GYM.Repository
{
    public class MiembroRepository
    {
        private readonly MiembroDb _db;

        public MiembroRepository(MiembroDb db)
        {
            _db = db;
        }

        public void RegistrarMiembro(Miembro miembro)
        {
            using var conn = _db.CrearConexion();
            conn.Open();

            string sql = "INSERT INTO Miembro(nombre_completo, cedula, telefono) VALUES(@nombre, @cedula, @telefono)";
            using var cmd = new SQLiteCommand(sql, conn);

            cmd.Parameters.AddWithValue("@nombre", miembro.NombreCompleto);
            cmd.Parameters.AddWithValue("@cedula", miembro.Cedula);
            cmd.Parameters.AddWithValue("@telefono", miembro.Telefono);

            cmd.ExecuteNonQuery();
        }

        public List<Miembro> ObtenerMiembros()
        {
            var lista = new List<Miembro>();

            using var conn = _db.CrearConexion();
            conn.Open();

            string sql = "SELECT * FROM Miembro";
            using var cmd = new SQLiteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Miembro
                {
                    NombreCompleto = reader["nombre_completo"].ToString(),
                    Cedula = reader["cedula"].ToString(),
                    Telefono = reader["telefono"].ToString()
                });
            }

            return lista;
        }

        public Miembro BuscarPorCedula(string cedula)
        {
            using var conn = _db.CrearConexion();
            conn.Open();

            string sql = "SELECT * FROM Miembro WHERE cedula=@cedula";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@cedula", cedula);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Miembro
                {
                    NombreCompleto = reader["nombre_completo"].ToString(),
                    Cedula = reader["cedula"].ToString(),
                    Telefono = reader["telefono"].ToString()
                };
            }

            return null;
        }

        public void ActualizarTelefono(string cedula, string telefono)
        {
            using var conn = _db.CrearConexion();
            conn.Open();

            string sql = "UPDATE Miembro SET telefono=@telefono WHERE cedula=@cedula";
            using var cmd = new SQLiteCommand(sql, conn);

            cmd.Parameters.AddWithValue("@telefono", telefono);
            cmd.Parameters.AddWithValue("@cedula", cedula);

            cmd.ExecuteNonQuery();
        }

        public void EliminarMiembro(string cedula)
        {
            using var conn = _db.CrearConexion();
            conn.Open();

            string sql = "DELETE FROM Miembro WHERE cedula=@cedula";
            using var cmd = new SQLiteCommand(sql, conn);

            cmd.Parameters.AddWithValue("@cedula", cedula);
            cmd.ExecuteNonQuery();
        }
    }
}