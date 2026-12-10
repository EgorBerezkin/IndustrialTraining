using System;
using System.Collections.Generic;
using System.Linq;
using LibraryAvtokombinat.Interfaces;
using LibraryAvtokombinat.Models;
using Npgsql;

namespace LibraryAvtokombinat.Services
{
    public class ScheduleService
    {
        private readonly IWorkShiftService workShiftService;
        public ScheduleService(IWorkShiftService workShiftService)
        {
            this.workShiftService = workShiftService;
        }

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
            return workShiftService.CheckShiftOverlap(shift, excludedShiftId);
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
