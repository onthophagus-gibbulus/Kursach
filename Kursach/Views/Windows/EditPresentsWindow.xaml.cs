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
        public EditPresentsWindow()
        {
            EditWindowVM editWindowVM = new EditWindowVM();
            InitializeComponent();
            editWindowVM.Dialog += Dialog;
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
