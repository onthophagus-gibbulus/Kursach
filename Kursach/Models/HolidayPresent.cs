using System;
using System.Collections.Generic;
using System.Text;

namespace Kursach.Models
{
    public class HolidayPresent
    {
        public HolidayPresent(int id, Holiday holiday, Person person, Present present) { 
            Id = id;
            Holiday = holiday;
            Person = person;
            Present = present;
        }
        public HolidayPresent() 
        { }
        public int Id { get; set; }
        public Holiday? Holiday { get; set; }
        public Person? Person { get; set; }
        public Present? Present { get; set; }
    }
}
