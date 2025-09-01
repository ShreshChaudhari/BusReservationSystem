using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace booking_json
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<Seat> seats;

        public MainWindow()
        {
            InitializeComponent();

            seats = new ObservableCollection<Seat>()
            {
                new Seat()
                {
                    Name = "Seat001",
                },
                new Seat()
                {
                    Name = "Seat002",
                },
                new Seat()
                {
                    Name = "Seat003",
                },
                new Seat()
                {
                    Name = "Seat004",
                },
                new Seat()
                {
                    Name = "Seat005",
                },
                new Seat()
                {
                    Name = "Seat006",
                },
                new Seat()
                {
                    Name = "Seat007",
                },
                new Seat()
                {
                    Name = "Seat008",
                },
                new Seat()
                {
                    Name = "Seat009",
                },
                new Seat()
                {
                    Name = "Seat010",
                },
                new Seat()
                {
                    Name = "Seat011",
                },
                new Seat()
                {
                    Name = "Seat012",
                },
                new Seat()
                {
                    Name = "Seat013",
                },
                new Seat()
                {
                    Name = "Seat014",
                },
                new Seat()
                {
                    Name = "Seat015",
                },
                new Seat()
                {
                    Name = "Seat016",
                },
                new Seat()
                {
                    Name = "Seat017",
                },
                new Seat()
                {
                    Name = "Seat018",
                },
                new Seat()
                {
                    Name = "Seat019",
                },
                new Seat()
                {
                    Name = "Seat020",
                },
            };

            seatsItemsControl.ItemsSource = seats;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = (Button)sender;
                if (button.DataContext is Seat seat)
                {
                    if (seat.IsReserved)
                        MessageBox.Show("Seat reserved.");
                    else
                        seatTextBox.Text = seat.Name;
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        private void allocateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //validations
                //checking if empty name
                if (string.IsNullOrEmpty(passengerNameTextBox.Text))
                    return;
                
                //checking if empty seat num
                if (string.IsNullOrEmpty(seatTextBox.Text))
                    return;

                //checking if seat is number 
                if (double.TryParse(passengerNameTextBox.Text, out double test))
                {
                    MessageBox.Show("A Passenger name cannot be a number.");
                    return;
                }

                var seat = seats.FirstOrDefault(s => s.Name == seatTextBox.Text);
                //checking if seat is empty
                if (seat != null)
                {
                    //checking if already Reserved
                    if (seat.IsReserved)
                    {
                        MessageBox.Show("Seat Reserved. Please select another seat");
                    }
                    else
                    {   
                        //add a seat and isreserved 
                        seat.PassengerName = passengerNameTextBox.Text;
                        seat.IsReserved = true;
                    }
                }
                //if user types a seat and is not in our list 
                else MessageBox.Show($"{seatTextBox.Text} is not available. Please select from given range");
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        private void deleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(filterTextBox.Text))
                {
                    Seat seat = null;
                    //check which is radio selected  
                    if (seatRadioButton.IsChecked == true)
                    {
                        //search name typed is in name 
                        seat = seats.FirstOrDefault(s => s.Name.ToLower() == filterTextBox.Text.ToLower());
                    }
                    else if (passengerRadioButton.IsChecked == true)
                    {
                        //search name typed is in name and matches
                        seat = seats.FirstOrDefault(s => (!string.IsNullOrEmpty(s.PassengerName) && s.PassengerName.ToLower() == filterTextBox.Text.ToLower()));
                    }

                    //chceking if nothing is entered to delete
                    if (seat != null)
                    {
                        seat.PassengerName = "";
                        seat.IsReserved = false;
                    }
                    else MessageBox.Show($"No entry found with the name {filterTextBox.Text}");
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        //load data from json
        private void loadButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //json 
                var jsonFilePath = $"seating.json";

                //if no file exists
                if (!File.Exists(jsonFilePath))
                {
                    MessageBox.Show($"seating.json file doesn't exist.");
                    return;
                }

                seats.Clear();

                var json = File.ReadAllText(jsonFilePath);
                var _seats = Seat.Deserialize(json);
                _seats.ForEach(s => seats.Add(s));
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        //save seats into json
        private void saveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //giving filename, serazing
                //write into file 
                var jsonFilePath = $"seating.json";
                var json = Seat.Serialize(seats.ToList());
                File.WriteAllText(jsonFilePath, json);
                MessageBox.Show("Saved Successfully.");
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        //reset button clearing the list 
        private void resetButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                foreach (var seat in seats)
                {
                    seat.IsReserved = false;
                    seat.PassengerName = "";
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }
    }

    public partial class Seat : INotifyPropertyChanged
    {
        [JsonIgnore]
        private string _name;
        [JsonIgnore]
        private string _purchaserName;
        [JsonIgnore]
        private bool _isReserved = false;

        public string Name
        {
            get { return _name; }
            set
            {
                _name = value;
                OnPropertyChagned(nameof(Name));
            }
        }

        public string PassengerName
        {
            get { return _purchaserName; }
            set
            {
                _purchaserName = value;
                OnPropertyChagned(nameof(PassengerName));
            }
        }

        public bool IsReserved
        {
            get { return _isReserved; }
            set
            {
                _isReserved = value;
                OnPropertyChagned(nameof(IsReserved));
            }
        }


        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChagned(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public partial class Seat
    {
        public static string Serialize(List<Seat> seats) =>
            JsonConvert.SerializeObject(seats);

        public static List<Seat> Deserialize(string json) =>
            JsonConvert.DeserializeObject<List<Seat>>(json);
    }
}

