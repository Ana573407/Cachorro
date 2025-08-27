using PETDesafio.Data;
using PETDesafio.Models;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace PETDesafio.Repository
{
    public class ConsultaRepository
    {
        public void Inserir(Consulta c)
        {
            using var conn = PetDb.GetConnection();
            conn.Open();

            var cmd = new SqlCommand("INSERT INTO Consultas (IdCachorro, Data) VALUES (@idCachorro, @data)", conn);
            cmd.Parameters.AddWithValue("@idCachorro", c.IdCachorro);
            cmd.Parameters.AddWithValue("@data", c.Data);

            cmd.ExecuteNonQuery();
        }

        public List<Consulta> Listar()
        {
            var lista = new List<Consulta>();

            using var conn = PetDb.GetConnection();
            conn.Open();

            var cmd = new SqlCommand("SELECT IdConsulta, IdCachorro, Data FROM Consultas", conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                var consulta = new Consulta
                {
                    IdConsulta = (int)reader["IdConsulta"],
                    IdCachorro = (int)reader["IdCachorro"],
                    Data = (System.DateTime)reader["Data"]
                };
                lista.Add(consulta);
            }

            return lista;
        }

        public void Atualizar(Consulta c)
        {
            using var conn = PetDb.GetConnection();
            conn.Open();

            var cmd = new SqlCommand("UPDATE Consultas SET IdCachorro = @idCachorro, Data = @data WHERE IdConsulta = @id", conn);
            cmd.Parameters.AddWithValue("@idCachorro", c.IdCachorro);
            cmd.Parameters.AddWithValue("@data", c.Data);
            cmd.Parameters.AddWithValue("@id", c.IdConsulta);

            cmd.ExecuteNonQuery();
        }

        public void Deletar(int id)
        {
            using var conn = PetDb.GetConnection();
            conn.Open();

            var cmd = new SqlCommand("DELETE FROM Consultas WHERE IdConsulta = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }
    }
}
