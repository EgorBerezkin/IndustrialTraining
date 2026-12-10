using System;
using System.Collections.Generic;
using LibraryAvtokombinat.Models;

namespace LibraryAvtokombinat.Interfaces
{
    public interface IWorkShiftService
    {
        List<WorkShift> GetAllShifts();
        List<WorkShift> GetShiftsByDate(DateTime date);
        void AddShift(WorkShift shift);
        void UpdateShift(WorkShift shift);
        void DeleteShift(int id);
        bool CheckShiftOverlap(WorkShift shift, int? excludedShiftId = null);
    }
}
