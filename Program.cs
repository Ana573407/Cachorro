using System;
using PETDesafio.Models;
using PETDesafio.Repository;

namespace PETDesafio
{
    class Program
    {
        static void Main(string[] args)
        {
            var cachorroRepo = new CachorroRepository();
            var consultaRepo = new ConsultaRepository();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA VETERINÁRIO ===");
                Console.WriteLine("1. Cadastrar cachorro");
                Console.WriteLine("2. Listar cachorros");
                Console.WriteLine("3. Atualizar cachorro");
                Console.WriteLine("4. Deletar cachorro");
                Console.WriteLine("5. Cadastrar consulta");
                Console.WriteLine("6. Listar consultas");
                Console.WriteLine("0. Sair");
                Console.Write("Escolha uma opção: ");
                var opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        CadastrarCachorro(cachorroRepo);
                        break;
                    case "2":
                        ListarCachorros(cachorroRepo);
                        break;
                    case "3":
                        AtualizarCachorro(cachorroRepo);
                        break;
                    case "4":
                        DeletarCachorro(cachorroRepo);
                        break;
                    case "5":
                        CadastrarConsulta(consultaRepo, cachorroRepo);
                        break;
                    case "6":
                        ListarConsultas(consultaRepo);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }

                Console.WriteLine("\nPressione Enter para continuar...");
                Console.ReadLine();
            }
        }

        static void CadastrarCachorro(CachorroRepository repo)
        {
            Console.Write("Nome: ");
            string nome = Console.ReadLine();
            Console.Write("Raça: ");
            string raca = Console.ReadLine();

            repo.Inserir(new Cachorro { Nome = nome, Raca = raca });
            Console.WriteLine("Cachorro cadastrado com sucesso!");
        }

        static void ListarCachorros(CachorroRepository repo)
        {
            var lista = repo.Listar();
            foreach (var c in lista)
                Console.WriteLine($"{c.Id}: {c.Nome} ({c.Raca})");
        }

        static void AtualizarCachorro(CachorroRepository repo)
        {
            Console.Write("ID do cachorro: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Novo nome: ");
            string nome = Console.ReadLine();

            Console.Write("Nova raça: ");
            string raca = Console.ReadLine();

            repo.Atualizar(new Cachorro { Id = id, Nome = nome, Raca = raca });
            Console.WriteLine("Cachorro atualizado!");
        }

        static void DeletarCachorro(CachorroRepository repo)
        {
            Console.Write("ID do cachorro a deletar: ");
            int id = int.Parse(Console.ReadLine());

            repo.Deletar(id);
            Console.WriteLine("Cachorro deletado.");
        }

        static void CadastrarConsulta(ConsultaRepository consultaRepo, CachorroRepository cachorroRepo)
        {
            var cachorros = cachorroRepo.Listar();
            if (cachorros.Count == 0)
            {
                Console.WriteLine("Nenhum cachorro cadastrado.");
                return;
            }

            Console.WriteLine("Cachorros disponíveis:");
            foreach (var c in cachorros)
                Console.WriteLine($"{c.Id}: {c.Nome}");

            Console.Write("ID do cachorro para a consulta: ");
            int idCachorro = int.Parse(Console.ReadLine());

            Console.Write("Data da consulta (yyyy-MM-dd): ");
            DateTime data = DateTime.Parse(Console.ReadLine());

            var consulta = new Consulta
            {
                IdCachorro = idCachorro,
                Data = data
            };

            consultaRepo.Inserir(consulta);

            Console.WriteLine("Consulta cadastrada!");
        }

        static void ListarConsultas(ConsultaRepository repo)
        {
            var consultas = repo.Listar();
            foreach (var con in consultas)
                Console.WriteLine($"Consulta {con.IdConsulta} - Cachorro {con.IdCachorro} - {con.Data:dd/MM/yyyy}");
        }
    }
}
