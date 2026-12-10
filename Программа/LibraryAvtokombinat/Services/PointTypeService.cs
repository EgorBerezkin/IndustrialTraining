using System.Collections.Generic;
using LibraryAvtokombinat.Interfaces;
using LibraryAvtokombinat.Models;
using Npgsql;

namespace LibraryAvtokombinat.Services
{
    public class PointTypeService : IPointTypeService
    {
        private DatabaseConnection databaseConnection = new DatabaseConnection();

        // Получение всех типов точек
        public List<PointType> GetAllPointTypes()
        {
            List<PointType> pointTypes = new List<PointType>();
            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"SELECT id, name
                                    FROM point_types
                                    ORDER BY id";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                using (NpgsqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        PointType pointType = new PointType();
                        pointType.Id = reader.GetInt32(0);
                        pointType.Name = reader.GetString(1);
                        pointTypes.Add(pointType);
                    }
                }
            }
            return pointTypes;
        }
    }
}
