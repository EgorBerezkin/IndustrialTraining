using System;
using System.Collections.Generic;
using LibraryAvtokombinat.Models;
using Npgsql;

namespace LibraryAvtokombinat.Services
{
    public class RouteService
    {
        private DatabaseConnection databaseConnection = new DatabaseConnection();

        // Получение всех маршрутов
        public List<Route> GetAllRoutes()
        {
            List<Route> routes = new List<Route>();
            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"SELECT id, name
                                    FROM routes
                                    ORDER BY id";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                using (NpgsqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Route route = new Route();
                        route.Id = reader.GetInt32(0);
                        route.Name = reader.GetString(1);
                        routes.Add(route);
                    }
                }
            }
            return routes;
        }
        // Получение маршрута по ID
        public Route GetRouteById(int id)
        {
            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"SELECT id, name
                                    FROM routes
                                    WHERE id = @id";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    using (NpgsqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Route
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1)
                            };
                        }
                    }
                }
            }
            return null;
        }
        // Добавление маршрута
        public void AddRoute(Route route)
        {
            if (string.IsNullOrWhiteSpace(route.Name))
            {
                throw new ArgumentException("Введите название маршрута.");
            }

            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"INSERT INTO routes (name)
                                    VALUES (@name)";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", route.Name.Trim());
                    command.ExecuteNonQuery();
                }
            }
        }
        // Изменение маршрута
        public void UpdateRoute(Route route)
        {
            if (string.IsNullOrWhiteSpace(route.Name))
            {
                throw new ArgumentException("Введите название маршрута.");
            }

            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"UPDATE routes
                                    SET name = @name
                                    WHERE id = @id";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", route.Id);
                    command.Parameters.AddWithValue("@name", route.Name.Trim());
                    command.ExecuteNonQuery();
                }
            }
        }
        // Удаление маршрута
        public void DeleteRoute(int id)
        {
            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"DELETE FROM routes
                                    WHERE id = @id";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
