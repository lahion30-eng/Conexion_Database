using System.Data.SQLite;

namespace GYM.Database
{
    public class MiembroDb
    {
        private readonly string _connectionString = "Data Source=miembros.db;Version=3;";

        public SQLiteConnection CrearConexion()
        {
            return new SQLiteConnection(_connectionString);
        }

        public void Inicializar()
        {
            using var conn = CrearConexion();
            conn.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Miembro(
                            nombre_completo TEXT,
                            cedula TEXT PRIMARY KEY,
                            telefono TEXT
                          );";

            using var cmd = new SQLiteCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }
    }
}
