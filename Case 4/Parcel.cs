using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Case_4
{
    public class Parcel : INotifyPropertyChanged
    {
        private string status;

        public string Status
        {
            get => status;
            set
            {
                status = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Status)));
            }
        }

        public double Weight { get; set; }
        public string SendDate { get; set; }
        public string ArrivalDate { get; set; }
        public string Material { get; set; }
        public string Receiver { get; set; }
        public string Sender { get; set; }
        public string Address { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
    }

}
