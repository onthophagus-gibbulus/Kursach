using System;
using System.Collections.Generic;
using System.Text;

namespace Kursach.Models
{
    public class HolidayCategory
    {
        public HolidayCategory(int id, string name)
        {
            Id = id;
            Name = name;
        }
        public HolidayCategory() { }
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<Holiday> Holidays { get; set; } = new List<Holiday>();
        public override string ToString()
        {
            return Name;
        }
    }
}
