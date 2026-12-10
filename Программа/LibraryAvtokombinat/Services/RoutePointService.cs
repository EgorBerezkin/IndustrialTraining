using System;
using System.Collections.Generic;
using LibraryAvtokombinat.Interfaces;
using LibraryAvtokombinat.Models;
using Npgsql;

namespace LibraryAvtokombinat.Services
{
    public class RoutePointService : IRoutePointService
    {
        private DatabaseConnection databaseConnection = new DatabaseConnection();
        // Получение всех точек определённого маршрута
        public List<RoutePoint> GetPointsByRouteId(int routeId)
        {
            List<RoutePoint> points = new List<RoutePoint>();
            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"SELECT rp.id, rp.route_id, rp.city_name, rp.point_name, rp.point_type_id, rp.sequence_number, pt.name AS point_type_name
                                    FROM route_points rp
                                    INNER JOIN point_types pt ON rp.point_type_id = pt.id
                                    WHERE rp.route_id = @route_id
                                    ORDER BY rp.sequence_number";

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
                            point.PointTypeId = reader.GetInt32(4);
                            point.SequenceNumber = reader.GetInt32(5);
                            point.PointTypeName = reader.GetString(6);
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
                string query = @"INSERT INTO route_points (route_id, city_name, point_name, point_type_id, sequence_number)
                                    VALUES ( @route_id, @city_name, @point_name, @point_type_id, @sequence_number)
                                    RETURNING id";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@route_id", point.RouteId);
                    command.Parameters.AddWithValue("@city_name", point.CityName.Trim());
                    command.Parameters.AddWithValue("@point_name", point.PointName.Trim());
                    command.Parameters.AddWithValue("@point_type_id", point.PointTypeId);
                    command.Parameters.AddWithValue("@sequence_number", point.SequenceNumber);
                    point.Id = (int)command.ExecuteScalar();
                }
            }
        }
        // Изменение точки маршрута
        public void UpdatePoint(RoutePoint point)
        {
            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                ValidatePoint(point);
                connection.Open();
                string query = @"UPDATE route_points
                                    SET city_name = @city_name, point_name = @point_name, point_type_id = @point_type_id, sequence_number = @sequence_number
                                    WHERE id = @id";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", point.Id);
                    command.Parameters.AddWithValue("@city_name", point.CityName.Trim());
                    command.Parameters.AddWithValue("@point_name", point.PointName.Trim());
                    command.Parameters.AddWithValue("@point_type_id", point.PointTypeId);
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
        }
    }
}
