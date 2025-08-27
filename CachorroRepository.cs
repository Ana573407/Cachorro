using PETDesafio.Data;
using PETDesafio.Models;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace PETDesafio.Repository
{
    public class CachorroRepository
    {
        public void Inserir(Cachorro c)
        {
            using var conn = PetDb.GetConnection();
            conn.Open();

            var cmd = new SqlCommand("INSERT INTO Cachorros (Nome, Raca) VALUES (@nome, @raca)", conn);
            cmd.Parameters.AddWithValue("@nome", c.Nome);
            cmd.Parameters.AddWithValue("@raca", c.Raca);

            cmd.ExecuteNonQuery();
        }

        public List<Cachorro> Listar()
        {
            var lista = new List<Cachorro>();

            using var conn = PetDb.GetConnection();
            conn.Open();

            var cmd = new SqlCommand("SELECT Id, Nome, Raca FROM Cachorros", conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                var cachorro = new Cachorro
                {
                    Id = (int)reader["Id"],
                    Nome = reader["Nome"].ToString(),
                    Raca = reader["Raca"].ToString()
                };
                lista.Add(cachorro);
            }

            return lista;
        }

        public void Atualizar(Cachorro c)
        {
            using var conn = PetDb.GetConnection();
            conn.Open();

            var cmd = new SqlCommand("UPDATE Cachorros SET Nome = @nome, Raca = @raca WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@nome", c.Nome);
            cmd.Parameters.AddWithValue("@raca", c.Raca);
            cmd.Parameters.AddWithValue("@id", c.Id);

            cmd.ExecuteNonQuery();
        }

        public void Deletar(int id)
        {
            using var conn = PetDb.GetConnection();
            conn.Open();

            var cmd = new SqlCommand("DELETE FROM Cachorros WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }
    }
}
