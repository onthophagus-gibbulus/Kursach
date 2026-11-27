using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Kursach.Models;

namespace Kursach.Data
{
    public static class TestData
    {
        public static ObservableCollection<Person> People { get; set; } = new ObservableCollection<Person>() {
            new Person(1, "Василий", "Брат", new DateTime(2000, 3, 26)),
            new Person(2, "Константин", "Друг", new DateTime(2008, 9, 12)),
            new Person(3, "Ирина", "Мать", new DateTime(1972, 3, 23))
        };
        public static ObservableCollection<Present> Presents { get; set; } = new ObservableCollection<Present>() {
            new Present(1, "Бульбулятор", "Бульбулирует бипки", 3500),
            new Present(2, "Деньги", "5000 рублей", 5000),
            new Present(3, "Тапки", "Стилевые тапки", 1200)
        };
        public static List<HolidayCategory> Categories { get; set; } = new List<HolidayCategory>()
        {
            new HolidayCategory(1, "Государственный"),
            new HolidayCategory(2, "Ежегодный"),
            new HolidayCategory(3, "Одноразовый")
        };
        public static ObservableCollection<Holiday> Holidays { get; set; } = new ObservableCollection<Holiday>()
        {
            new Holiday(1, "Новый Год", new DateTime(2026, 12, 31), Categories[0]),
            new Holiday(2, "День рождения Константина", (DateTime)People[1].BirthDate, Categories[1]),
            new Holiday(3, "Дембель", new DateTime(2027, 6, 19), Categories[2])
        };
        public static ObservableCollection<HolidayPresent> HolidayPresents { get; set; } = new ObservableCollection<HolidayPresent>()
        {
            new HolidayPresent(1, Holidays[0], People[2], Presents[2]),
            new HolidayPresent(2, Holidays[1], People[1], Presents[1]),
            new HolidayPresent(3, Holidays[2], People[0], Presents[0])
        };
    }
}
