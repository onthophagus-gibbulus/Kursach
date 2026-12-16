using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Kursach.Models
{
    public class HolidayPresent : INotifyPropertyChanged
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
        private Holiday? holiday;
        private Person? person;
        private Present? present;
        public Holiday? Holiday { get
            {
                return holiday;
            }
            set
            {
                holiday = value;
                OnPropertyChanged("Holiday");
            }
        }
        public Person? Person {
            get
            {
                return person;
            }
            set
            {
                person = value;
                OnPropertyChanged("Person");
            }
        }
        public Present? Present {
            get
            {
                return present;
            }
            set
            {
                present = value;
                OnPropertyChanged("Present");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}
