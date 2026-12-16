using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Kursach.Models
{
    public class Person : INotifyPropertyChanged
    {
        public Person(int id, string name, string relation, DateTime birthDate) 
        { 
            Id = id;
            Name = name;
            Relation = relation;
            BirthDate = birthDate;
        }
        public Person() { }
        public int Id { get; set; }
        private string name;
        private string relation;
        private DateTime? birthDate;
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
                OnPropertyChanged("Name");
            }
        }
        public string Relation
        {
            get
            {
                return relation;
            }
            set
            {
                relation = value;
                OnPropertyChanged("Relation");
            }
        }
        public DateTime? BirthDate
        {
            get
            {
                return birthDate;
            }
            set
            {
                birthDate = value;
                OnPropertyChanged("BirthDate");
            }
        }
        public ICollection<HolidayPresent> HolidayPresents { get; set; } = new List<HolidayPresent>();
        public override string ToString()
        {
            return $"{Id}) Имя: {Name}; Отношение: {Relation}; Дата рождения: {BirthDate}";
        }
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}
