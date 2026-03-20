using System;
using Microsoft.Data.SqlClient;

namespace HospitalApp
{
    class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "Server=localhost;Database=HospitalDB;User Id=sa;Password=Admin_12345;TrustServerCertificate=True;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    Console.WriteLine("=== ЛАБОРАТОРНА РОБОТА №4 ===\n");

                    Console.WriteLine("--- 1. ТОП 10 пацієнтів (сортування за ім'ям) ---");
                    string query1 = "SELECT TOP 10 full_name, birth_date FROM Patients ORDER BY full_name ASC";
                    ExecuteQuery(query1, connection);

                    Console.WriteLine("\n--- 2. Пацієнти, народжені між 1980 та 2000 роками ---");
                    string query2 = "SELECT full_name, birth_date FROM Patients WHERE birth_date BETWEEN '1980-01-01' AND '2000-12-31'";
                    ExecuteQuery(query2, connection);

                    Console.WriteLine("\n--- 3. Лікарі та їх спеціалізації (INNER JOIN) ---");
                    string query3 = @"SELECT d.full_name AS Doctor, s.name AS Specialization 
                                      FROM Doctors d 
                                      INNER JOIN Specializations s ON d.specialization_id = s.specialization_id";
                    ExecuteQuery(query3, connection);

                    Console.WriteLine("\n--- 4. Статистика за роками народження (MIN, MAX, AVG) ---");
                    string query4 = @"SELECT 
                                        MIN(YEAR(birth_date)) AS MinYear, 
                                        MAX(YEAR(birth_date)) AS MaxYear, 
                                        AVG(YEAR(birth_date)) AS AvgYear 
                                      FROM Patients";
                    ExecuteQuery(query4, connection);

                    Console.WriteLine("\n--- 5. Кількість прийомів у кожного лікаря (ID > 0) ---");
                    string query5 = @"SELECT doctor_id, COUNT(appointment_id) AS TotalAppointments 
                                      FROM Appointments 
                                      WHERE doctor_id > 0 
                                      GROUP BY doctor_id";
                    ExecuteQuery(query5, connection);

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Помилка підключення: {ex.Message}");
                }
            }
        }

        static void ExecuteQuery(string query, SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        Console.Write($"{reader.GetName(i), -20} | ");
                    }
                    Console.WriteLine("\n" + new string('-', 50));

                    while (reader.Read())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            if (reader[i] is DateTime dt)
                                Console.Write($"{dt.ToShortDateString(), -20} | ");
                            else
                                Console.Write($"{reader[i].ToString(), -20} | ");
                        }
                        Console.WriteLine();
                    }
                }
            }
        }
    }
}