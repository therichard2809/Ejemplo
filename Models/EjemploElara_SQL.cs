using MySql.Data.MySqlClient;
using System.Data;

namespace Ejemplo_Elara.Models
{
    public class EjemploElara_SQL
    {
        // --- MÉTODOS PARA EL CRUD DE PRODUCTOS ---

        public static DataTable Listar_Productos()
        {
            DataTable dt = new DataTable();
            using (MySqlConnection con = Conexion.conexion())
            {
                string query = "SELECT * FROM Productos ORDER BY Id DESC";
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public static DataTable Buscar_Productos(string termino)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection con = Conexion.conexion())
            {
                string query = "SELECT * FROM Productos WHERE Nombre LIKE @termino OR Categoria LIKE @termino ORDER BY Id DESC";
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@termino", "%" + termino + "%");
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public static void Insertar_Producto(Producto p)
        {
            using (MySqlConnection con = Conexion.conexion())
            {
                string query = "INSERT INTO Productos (Nombre, Precio, Categoria) VALUES (@nombre, @precio, @categoria)";
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@nombre", p.Nombre);
                    cmd.Parameters.AddWithValue("@precio", p.Precio);
                    cmd.Parameters.AddWithValue("@categoria", p.Categoria);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void Actualizar_Producto(Producto p)
        {
            using (MySqlConnection con = Conexion.conexion())
            {
                string query = "UPDATE Productos SET Nombre = @nombre, Precio = @precio, Categoria = @categoria WHERE Id = @id";
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", p.Id);
                    cmd.Parameters.AddWithValue("@nombre", p.Nombre);
                    cmd.Parameters.AddWithValue("@precio", p.Precio);
                    cmd.Parameters.AddWithValue("@categoria", p.Categoria);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void Eliminar_Producto(int id)
        {
            using (MySqlConnection con = Conexion.conexion())
            {
                string query = "DELETE FROM Productos WHERE Id = @id";
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // --- MÉTODO PARA EL LOGIN (Ejemplo que pediste) ---

        public static DataTable Buscar_Usuario(string email)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection con = Conexion.conexion())
            {
                string query = "SELECT * FROM Usuarios WHERE Email = @email";
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@email", email);
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public static bool Actualizar_Password(string email, string newHash)
        {
            using (MySqlConnection con = Conexion.conexion())
            {
                string query = "UPDATE Usuarios SET PasswordHash = @hash WHERE Email = @email";
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@hash", newHash);
                    cmd.Parameters.AddWithValue("@email", email);
                    con.Open();
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }

        public static void Insertar_Usuario(string fullName, string email, string passwordHash)
        {
            using (MySqlConnection con = Conexion.conexion())
            {
                string query = "INSERT INTO Usuarios (FullName, Email, PasswordHash) VALUES (@name, @email, @hash)";
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@name", fullName);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@hash", passwordHash);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}