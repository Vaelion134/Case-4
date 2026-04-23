using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Case_4
{
    /// <summary>
    /// Логика взаимодействия для Детали.xaml
    /// </summary>
    public partial class Детали : Window
    {
        public Детали(Parcel parcel)
        {
            InitializeComponent();
            DataContext = parcel;
        }
    }
}
