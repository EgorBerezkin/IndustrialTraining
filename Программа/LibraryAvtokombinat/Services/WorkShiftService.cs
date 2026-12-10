using System;
using System.Collections.Generic;
using LibraryAvtokombinat.Interfaces;
using LibraryAvtokombinat.Models;
using Npgsql;

namespace LibraryAvtokombinat.Services
{
    public class WorkShiftService : IWorkShiftService
    {
        private DatabaseConnection databaseConnection = new DatabaseConnection();

        // Получение всех смен
        public List<WorkShift> GetAllShifts()
        {
            List<WorkShift> shifts = new List<WorkShift>();

            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"SELECT id, start_time, end_time, driver_id, vehicle_id, route_id
                                    FROM work_shifts
                                    ORDER BY start_time";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                using (NpgsqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        WorkShift shift = new WorkShift();

                        shift.Id = reader.GetInt32(0);
                        shift.StartTime = reader.GetDateTime(1);
                        shift.EndTime = reader.GetDateTime(2);
                        shift.DriverId = reader.GetInt32(3);
                        shift.VehicleId = reader.GetInt32(4);
                        shift.RouteId = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5);

                        shifts.Add(shift);
                    }
                }
            }
            return shifts;
        }

        // Получение смен за определённую дату
        public List<WorkShift> GetShiftsByDate(DateTime date)
        {
            List<WorkShift> shifts = new List<WorkShift>();

            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"SELECT id, start_time, end_time, driver_id, vehicle_id, route_id
                                    FROM work_shifts
                                    WHERE start_time::date = @date
                                    ORDER BY start_time";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@date", date.Date);
                    using (NpgsqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            WorkShift shift = new WorkShift();
                            shift.Id = reader.GetInt32(0);
                            shift.StartTime = reader.GetDateTime(1);
                            shift.EndTime = reader.GetDateTime(2);
                            shift.DriverId = reader.GetInt32(3);
                            shift.VehicleId = reader.GetInt32(4);
                            shift.RouteId = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5);

                            shifts.Add(shift);
                        }
                    }
                }
            }
            return shifts;
        }

        // Добавление смены
        public void AddShift(WorkShift shift)
        {
            if (shift.EndTime <= shift.StartTime)
            {
                throw new ArgumentException("Время окончания смены должно быть позже времени начала.");
            }

            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"INSERT INTO work_shifts (start_time, end_time, driver_id, vehicle_id, route_id)
                                    VALUES (@start_time, @end_time, @driver_id, @vehicle_id, @route_id)";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@start_time", shift.StartTime);
                    command.Parameters.AddWithValue("@end_time", shift.EndTime);
                    command.Parameters.AddWithValue("@driver_id", shift.DriverId);
                    command.Parameters.AddWithValue("@vehicle_id", shift.VehicleId);
                    command.Parameters.AddWithValue("@route_id", shift.RouteId.HasValue ? (object)shift.RouteId.Value : DBNull.Value);

                    command.ExecuteNonQuery();
                }
            }
        }

        // Изменение смены
        public void UpdateShift(WorkShift shift)
        {
            if (shift.EndTime <= shift.StartTime)
            {
                throw new ArgumentException("Время окончания смены должно быть позже времени начала.");
            }
            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"UPDATE work_shifts
                                    SET start_time = @start_time, end_time = @end_time, driver_id = @driver_id, vehicle_id = @vehicle_id, route_id = @route_id
                                    WHERE id = @id";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", shift.Id);
                    command.Parameters.AddWithValue("@start_time", shift.StartTime);
                    command.Parameters.AddWithValue("@end_time", shift.EndTime);
                    command.Parameters.AddWithValue("@driver_id", shift.DriverId);
                    command.Parameters.AddWithValue("@vehicle_id", shift.VehicleId);
                    command.Parameters.AddWithValue("@route_id", shift.RouteId.HasValue ? (object)shift.RouteId.Value : DBNull.Value);

                    command.ExecuteNonQuery();
                }
            }
        }

        // Удаление смены
        public void DeleteShift(int id)
        {
            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query ="DELETE FROM work_shifts WHERE id = @id";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
        // Проверка пересечения рабочих смен
        public bool CheckShiftOverlap(WorkShift shift, int? excludedShiftId = null)
        {
            if (shift.EndTime <= shift.StartTime)
            {
                throw new ArgumentException("Время окончания смены должно быть позже времени начала.");
            }

            using (NpgsqlConnection connection = databaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"SELECT COUNT(*)
                                    FROM work_shifts
                                    WHERE (driver_id = @driver_id OR vehicle_id = @vehicle_id)
                                    AND start_time < @end_time
                                    AND end_time > @start_time";

                if (excludedShiftId.HasValue)
                {
                    query += " AND id <> @excluded_id";
                }

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@driver_id", shift.DriverId);
                    command.Parameters.AddWithValue("@vehicle_id", shift.VehicleId);
                    command.Parameters.AddWithValue("@start_time", shift.StartTime);
                    command.Parameters.AddWithValue("@end_time", shift.EndTime);

                    if (excludedShiftId.HasValue)
                    {
                        command.Parameters.AddWithValue("@excluded_id", excludedShiftId.Value);
                    }

                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }
    }
}
