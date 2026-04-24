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
using System.Collections.ObjectModel;


namespace Case_4
{
    /// <summary>
    /// Логика взаимодействия для Главное.xaml
    /// </summary>
    public partial class Главное : Window
    {
       

        public Главное()
        {
            InitializeComponent();
            DataContext = this;
            StatusList = new ObservableCollection<string>
            {
                "В пути",
                "Ожидает получателя",
                "Получена"
            };

            Parcels = new ObservableCollection<Parcel>
            {
                new Parcel
                {
                    Sender = "Иванов И.И.",
                    Receiver = "Петров П.П.",
                    Status = "В пути",
                    Weight = 2.5,
                    SendDate = "01.04.2026",
                    ArrivalDate = "05.04.2026",
                    Material = "Картон",
                    Address = "Москва"
                }
            };

            Branches = new ObservableCollection<Branch>
            {
                new Branch
                {
                    Name = "Москва",
                    Phone = "+7 999 111 22 33",
                    DirectorPhone = "+7 999 444 55 66"
                }
            };

            DataContext = this;
        }

        private void Info_Click(object sender, RoutedEventArgs e)
        {
            if (ParcelGrid.SelectedItem is Parcel parcel)
            {
                MessageBox.Show(parcel.Sender);
                new Детали(parcel).ShowDialog();
            }
        }
        public ObservableCollection<Parcel> Parcels { get; set; }
        public ObservableCollection<Branch> Branches { get; set; }
        public ObservableCollection<string> StatusList { get; set; }

    }
}

