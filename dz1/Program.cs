using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;


namespace _123www
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "Host=localhost;Port=5432;Database=StudDB;Username=postgres;Password=123;";

            //NpgsqlConnection connection = new NpgsqlConnection(connectionString);
            //connection.Open();
            //Console.WriteLine("Connection opened successfully!");

            //string query = "SELECT * FROM students";
            //NpgsqlCommand command = new NpgsqlCommand(query, connection);
            //NpgsqlDataReader reader = command.ExecuteReader();


            //while (reader.Read())
            //{
            //    Console.WriteLine("id" + " " + reader["id"] + " " + "Имя" + " " + reader["name1"] + " " + "Группа" + " " + reader["group"]);
            //}
            //reader.Close();
            //connection.Close();
            //Console.WriteLine("готово");
            //Console.ReadLine();


            DataTable datatable = new DataTable();
            Npgsqlsqlconnection connection = new Npgsqlconnection(connectionString);
            string query = "SELECT * FROM students";
            NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(query, connection);
            adapter.Fill(dataTable);

            Console.WriteLine("Соединение закрыто");
            foreach (DataRow row in datatable.Rows)
            {
                row["name1"];
                Console.WriteLine("id" + " " + row["id"] + " " + "Имя" + " " + row["name1"] + "Группа" + " " + row["group"]);

            }
            Console.WriteLine("готв");
            Console.ReadLine();
        }
    }