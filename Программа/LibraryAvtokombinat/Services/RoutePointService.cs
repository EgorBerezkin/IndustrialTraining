using System;
using System.Collections.Generic;
using LibraryAvtokombinat.Models;
using Npgsql;

namespace LibraryAvtokombinat.Services
{
    public class RoutePointService
    {
        private DatabaseConnection databaseConnection = new DatabaseConnection();

        // Получение всех точек определённого маршрута
        public List<RoutePoint> GetPointsByRouteId(int routeId)
        {
            List<RoutePoint> points = new List<RoutePoint>();
            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"SELECT id, route_id, city_name, point_name, point_type, sequence_number
                                    FROM route_points
                                    WHERE route_id = @route_id
                                    ORDER BY sequence_number";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@route_id", routeId);
                    using (NpgsqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            RoutePoint point = new RoutePoint();
                            point.Id = reader.GetInt32(0);
                            point.RouteId = reader.GetInt32(1);
                            point.CityName = reader.GetString(2);
                            point.PointName = reader.GetString(3);
                            point.PointType = reader.GetString(4);
                            point.SequenceNumber = reader.GetInt32(5);
                            points.Add(point);
                        }
                    }
                }
            }
            return points;
        }
        // Добавление точки маршрута
        public void AddPoint(RoutePoint point)
        {
            ValidatePoint(point);
            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"INSERT INTO route_points (route_id, city_name, point_name, point_type, sequence_number)
                                    VALUES (@route_id, @city_name, @point_name, @point_type, @sequence_number)";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@route_id", point.RouteId);
                    command.Parameters.AddWithValue("@city_name", point.CityName.Trim());
                    command.Parameters.AddWithValue("@point_name", point.PointName.Trim());
                    command.Parameters.AddWithValue("@point_type", point.PointType);
                    command.Parameters.AddWithValue("@sequence_number", point.SequenceNumber);
                    command.ExecuteNonQuery();
                }
            }
        }
        // Изменение точки маршрута
        public void UpdatePoint(RoutePoint point)
        {
            ValidatePoint(point);
            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"UPDATE route_points
                                    SET city_name = @city_name, point_name = @point_name, point_type = @point_type, sequence_number = @sequence_number
                                    WHERE id = @id AND route_id = @route_id";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", point.Id);
                    command.Parameters.AddWithValue("@route_id", point.RouteId);
                    command.Parameters.AddWithValue("@city_name", point.CityName.Trim());
                    command.Parameters.AddWithValue("@point_name", point.PointName.Trim());
                    command.Parameters.AddWithValue("@point_type", point.PointType);
                    command.Parameters.AddWithValue("@sequence_number", point.SequenceNumber);
                    command.ExecuteNonQuery();
                }
            }
        }
        // Удаление точки маршрута
        public void DeletePoint(int id)
        {
            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"DELETE FROM route_points
                                    WHERE id = @id";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
        // Проверка данных точки
        private void ValidatePoint(RoutePoint point)
        {
            if (point == null)
                throw new ArgumentNullException("point");
            if (point.RouteId <= 0)
                throw new ArgumentException("Выберите маршрут.");
            if (string.IsNullOrWhiteSpace(point.CityName))
                throw new ArgumentException("Введите название города.");
            if (string.IsNullOrWhiteSpace(point.PointName))
                throw new ArgumentException("Введите название остановки.");
            if (point.SequenceNumber <= 0)
                throw new ArgumentException("Порядковый номер должен быть больше нуля.");
            if (point.PointType != "Начальная" && point.PointType != "Промежуточная" && point.PointType != "Конечная")
            {
                throw new ArgumentException("Неверный тип точки маршрута.");
            }
        }
    }
}
