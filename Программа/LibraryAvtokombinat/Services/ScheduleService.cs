using System;
using System.Collections.Generic;
using System.Linq;
using LibraryAvtokombinat.Models;
using Npgsql;

namespace LibraryAvtokombinat.Services
{
    public class ScheduleService
    {
        private DatabaseConnection databaseConnection = new DatabaseConnection();
        private WorkShiftService workShiftService = new WorkShiftService();

        // Получение графика работы за выбранную дату
        public List<WorkShift> GetScheduleByDate(DateTime date)
        {
            return workShiftService.GetShiftsByDate(date);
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

        // Формирование графика работы за выбранную дату
        public List<WorkShift> BuildSchedule(DateTime date)
        {
            List<WorkShift> schedule = GetScheduleByDate(date);
            schedule = schedule.OrderBy(shift => shift.StartTime).ToList();
            return schedule;
        }
    }
}
