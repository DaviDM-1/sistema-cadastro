using System;
using System.Collections.Generic;

class Program
{
    static BancoDeDados db = new BancoDeDados();

    static void Main()
    {
        while (true)
        {

            Console.WriteLine("=== SISTEMA DE CADASTRO ===");
            Console.WriteLine("1 - Cadastrar Usuário");
            Console.WriteLine("2 - Listar Usuários");
            Console.WriteLine("3 - Sair");
            Console.Write("\nEscolha: ");

            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    CadastrarUsuario();
                    break;
                case "2":
                    ListarUsuarios();
                    break;
                case "3":
                    return;
            }
        }
    }

    static void CadastrarUsuario()
    {
        Console.WriteLine("=== CADASTRAR USUÁRIO ===\n");

        Usuario novoUsuario = new Usuario();

        Console.Write("Nome: ");
        novoUsuario.Nome = Console.ReadLine();

        Console.Write("Email: ");
        novoUsuario.Email = Console.ReadLine();

        Console.Write("Telefone: ");
        novoUsuario.Telefone = Console.ReadLine();

        db.CadastrarUsuario(novoUsuario);

        Console.WriteLine("\nUsuário cadastrado com sucesso!");
    }

    static void ListarUsuarios()
    {
        Console.WriteLine("=== USUÁRIOS CADASTRADOS ===\n");

        List<Usuario> usuarios = db.BuscarUsuarios();

        if (usuarios.Count == 0)
        {
            Console.WriteLine("Nenhum usuário cadastrado.");
        }
        else
        {
            foreach (var usuario in usuarios)
            {
                Console.WriteLine($"ID: {usuario.Id}");
                Console.WriteLine($"Nome: {usuario.Nome}");
                Console.WriteLine($"Email: {usuario.Email}");
                Console.WriteLine($"Telefone: {usuario.Telefone}");
                Console.WriteLine("----------------------------");
            }
        }
    }
}