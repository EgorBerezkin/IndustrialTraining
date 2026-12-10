using System;
using System.Collections.Generic;
using LibraryAvtokombinat.Interfaces;
using LibraryAvtokombinat.Models;
using Npgsql;

namespace LibraryAvtokombinat.Services
{
    public class RouteService : IRouteService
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
                using (NpgsqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string deletePointsQuery = "DELETE FROM route_points WHERE route_id = @id";
                        using (NpgsqlCommand command = new NpgsqlCommand(deletePointsQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@id", id);
                            command.ExecuteNonQuery();
                        }
                        string deleteRouteQuery = "DELETE FROM routes WHERE id = @id";
                        using (NpgsqlCommand command = new NpgsqlCommand(deleteRouteQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@id", id);
                            command.ExecuteNonQuery();
                        }
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
        public int SaveRoute(string routeName, List<RoutePoint> points, int? routeId = null)
        {
            if (string.IsNullOrWhiteSpace(routeName))
                throw new ArgumentException("Введите название маршрута.");
            if (points == null || points.Count < 2)
                throw new ArgumentException("Маршрут должен содержать минимум две точки.");

            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                using (NpgsqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int currentRouteId;
                        if (routeId.HasValue)
                        {
                            // Изменение маршрута
                            string updateQuery = @"UPDATE routes
                                                    SET name = @name
                                                    WHERE id = @id";

                            using (NpgsqlCommand command = new NpgsqlCommand(updateQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@id", routeId.Value);
                                command.Parameters.AddWithValue("@name", routeName.Trim());
                                command.ExecuteNonQuery();
                            }
                            currentRouteId = routeId.Value;
                            // Удаление старых точек маршрута
                            string deleteQuery = @"DELETE FROM route_points
                                                    WHERE route_id = @route_id";

                            using (NpgsqlCommand command = new NpgsqlCommand(deleteQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@route_id", currentRouteId);
                                command.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // Создание маршрута
                            string insertQuery = @"INSERT INTO routes (name)
                                                    VALUES (@name)
                                                    RETURNING id";

                            using (NpgsqlCommand command = new NpgsqlCommand(insertQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@name", routeName.Trim());
                                currentRouteId = Convert.ToInt32(command.ExecuteScalar());
                            }
                        }
                        // Добавление точек маршрута
                        string pointQuery = @"INSERT INTO route_points (route_id, city_name, point_name, point_type_id, sequence_number)
                                                VALUES (@route_id, @city_name, @point_name, @point_type_id, @sequence_number)";

                        foreach (RoutePoint point in points)
                        {
                            using (NpgsqlCommand command = new NpgsqlCommand(pointQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@route_id", currentRouteId);
                                command.Parameters.AddWithValue("@city_name", point.CityName);
                                command.Parameters.AddWithValue("@point_name", point.PointName);
                                command.Parameters.AddWithValue("@point_type_id", point.PointTypeId);
                                command.Parameters.AddWithValue("@sequence_number", point.SequenceNumber);
                                command.ExecuteNonQuery();
                            }
                        }
                        transaction.Commit();
                        return currentRouteId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
