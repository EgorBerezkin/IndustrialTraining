using System;
using System.Collections.Generic;
using LibraryAvtokombinat.Interfaces;
using LibraryAvtokombinat.Models;
using Npgsql;

namespace LibraryAvtokombinat.Services
{
    public class DriverService : IDriverService
    {
        private DatabaseConnection databaseConnection = new DatabaseConnection();
        // Получение списка всех водителей
        public List<Driver> GetAllDrivers()
        {
            List<Driver> drivers = new List<Driver>();
            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query = "SELECT id, fio, phone FROM drivers";
                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                using (NpgsqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Driver driver = new Driver();

                        driver.Id = reader.GetInt32(0);
                        driver.FIO = reader.GetString(1);
                        driver.Phone = reader.IsDBNull(2) ? "" : reader.GetString(2);
                        drivers.Add(driver);
                    }
                }
            }
            return drivers;
        }

        // Добавление нового водителя
        public void AddDriver(Driver driver)
        {
            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"INSERT INTO drivers (fio, phone)
                                    VALUES (@fio, @phone)";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@fio", driver.FIO);
                    command.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(driver.Phone) ? (object)DBNull.Value : driver.Phone);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Изменение данных водителя
        public void UpdateDriver(Driver driver)
        {
            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"UPDATE drivers
                                    SET fio = @fio, phone = @phone
                                    WHERE id = @id";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", driver.Id);
                    command.Parameters.AddWithValue("@fio", driver.FIO);
                    command.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(driver.Phone) ? (object)DBNull.Value : driver.Phone);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Удаление водителя
        public void DeleteDriver(int id)
        {
            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query ="DELETE FROM drivers WHERE id = @id";
                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
