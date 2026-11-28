using Kursach.Data;
using Kursach.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Kursach.ViewModels
{
    public class HolidaysVM
    {
        public ObservableCollection<Holiday> Holidays { get; set; }
        public List<HolidayCategory> Categories { get; set; }
        public HolidaysVM() 
        {
            Holidays = TestData.Holidays;
            Categories = TestData.Categories;
        }
    }
}
