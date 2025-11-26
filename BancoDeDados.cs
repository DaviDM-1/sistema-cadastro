using MySqlConnector;

public class BancoDeDados
{
    private string connectionString = "Server=localhost;Database=cadastro;User ID=root;Password=123456;";



    public void CadastrarUsuario(Usuario usuario)
    {
        using (MySqlConnection conexao = new MySqlConnection(connectionString))
        {
            conexao.Open();
            
            string sql = @"INSERT INTO usuarios (nome, email, telefone) 
                          VALUES (@nome, @email, @telefone)";
            
            MySqlCommand comando = new MySqlCommand(sql, conexao);
            comando.Parameters.AddWithValue("@nome", usuario.Nome);
            comando.Parameters.AddWithValue("@email", usuario.Email);
            comando.Parameters.AddWithValue("@telefone", usuario.Telefone);
            
            comando.ExecuteNonQuery();
        }
    }



    public List<Usuario> BuscarUsuarios()
    {
        List<Usuario> usuarios = new List<Usuario>();
        
        using (MySqlConnection conexao = new MySqlConnection(connectionString))
        {
            conexao.Open();
            
            string sql = "SELECT * FROM usuarios";
            MySqlCommand comando = new MySqlCommand(sql, conexao);
            
            MySqlDataReader reader = comando.ExecuteReader();
            
            while (reader.Read())
            {
                Usuario usuario = new Usuario
                {
                    Id = reader.GetInt32("id"),
                    Nome = reader.GetString("nome"),
                    Email = reader.GetString("email"),
                    Telefone = reader.GetString("telefone")
                };
                usuarios.Add(usuario);
            }
        }
        
        return usuarios;
    }
}