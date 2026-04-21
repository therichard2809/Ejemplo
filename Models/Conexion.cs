using MySql.Data.MySqlClient;

namespace Ejemplo_Elara.Models
{
    public class Conexion
    {
        public static MySqlConnection conexion()
        {
            // Detectamos el entorno de ejecución
            string ambiente = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";

            string server, database, user, password, port;

            if (ambiente == "Development")
            {
                // --- CONFIGURACIÓN PARA DESARROLLO (Local o Red Local) ---
                server = "localhost"; // O la IP de tu PC si la DB está en otro lado
                database = "ejemplo_elara_db";
                user = "rich";
                password = "300920"; // Tu contraseña local
                port = "3306";
            }
            else
            {
                // --- CONFIGURACIÓN PARA PRODUCCIÓN (Servidor Remoto) ---
                server = "localhost";
                database = "elara_db";  
                user = "rich";
                password = "300920";
                port = "3306";
            }

            // Cadena de conexión optimizada para MySQL remoto con soporte para Emojis
            string connectionString = $"Server={server};Port={port};Database={database};Uid={user};Pwd={password};AllowZeroDateTime=True;ConvertZeroDateTime=True;CharSet=utf8mb4;";

            return new MySqlConnection(connectionString);
        }
    }
}