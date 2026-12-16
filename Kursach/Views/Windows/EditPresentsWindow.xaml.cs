using Kursach.Data;
using Kursach.Models;
using Kursach.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Kursach.Views.Windows
{
    /// <summary>
    /// Логика взаимодействия для EditPresentsWindow.xaml
    /// </summary>
    public partial class EditPresentsWindow : Window
    {
        public HolidayPresent TempPresent { get; set; }
        public EditPresentsWindow(HolidayPresent? holidayPresent, ApplicationContext db)
        {
            if (holidayPresent != null)
                TempPresent = holidayPresent;
            EditWindowVM editWindowVM = new EditWindowVM(TempPresent, db);
            InitializeComponent();
            editWindowVM.DialogHandler += Dialog;
            this.DataContext = editWindowVM;
        }
        public void Dialog(object sender, EventArgs e)
        {
            if(sender != null && sender is HolidayPresent present)
            {
                TempPresent = present;
                DialogResult = true;
            }
            else
            {
                DialogResult = false;
            }
        }
    }
}
