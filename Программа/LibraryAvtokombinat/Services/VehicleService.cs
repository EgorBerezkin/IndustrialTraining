using System.Collections.Generic;
using LibraryAvtokombinat.Interfaces;
using LibraryAvtokombinat.Models;
using Npgsql;

namespace LibraryAvtokombinat.Services
{
    public class VehicleService : IVehicleService
    {
        private DatabaseConnection databaseConnection = new DatabaseConnection();
        // Получение списка транспортных средств
        public List<Vehicle> GetAllVehicles()
        {
            List<Vehicle> vehicles = new List<Vehicle>();

            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"SELECT id, brand, registration_number
                                    FROM vehicles
                                    ORDER BY id";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                using (NpgsqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Vehicle vehicle = new Vehicle();
                        vehicle.Id = reader.GetInt32(0);
                        vehicle.Brand = reader.GetString(1);
                        vehicle.RegistrationNumber = reader.GetString(2);

                        vehicles.Add(vehicle);
                    }
                }
            }
            return vehicles;
        }
        // Добавление транспортного средства
        public void AddVehicle(Vehicle vehicle)
        {
            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"INSERT INTO vehicles (brand, registration_number)
                                    VALUES (@brand, @registration_number)";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@brand", vehicle.Brand);
                    command.Parameters.AddWithValue("@registration_number", vehicle.RegistrationNumber);

                    command.ExecuteNonQuery();
                }
            }
        }
        // Изменение транспортного средства
        public void UpdateVehicle(Vehicle vehicle)
        {
            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"UPDATE vehicles
                                    SET brand = @brand, registration_number = @registration_number
                                    WHERE id = @id";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", vehicle.Id);
                    command.Parameters.AddWithValue("@brand", vehicle.Brand);
                    command.Parameters.AddWithValue("@registration_number", vehicle.RegistrationNumber);

                    command.ExecuteNonQuery();
                }
            }
        }
        // Удаление транспортного средства
        public void DeleteVehicle(int id)
        {
            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM vehicles WHERE id = @id";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
