using Slavchenkov_Autoservice;
using System;
using System.Collections.Generic;
using System.Globalization;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Familiya_Autoservice
{
    /// <summary>
    /// Логика взаимодействия для SignUpPage.xaml
    /// </summary>
    public partial class SignUpPage : Page
    {
        public SignUpPage()
        {
            InitializeComponent();
        }

        private Service _currentService = new Service();
        private ClientService _currentClientService = new ClientService();

        public SignUpPage(Service SelectedService)
        {
            InitializeComponent();
            if (SelectedService != null)
                this._currentService = SelectedService;
            DataContext = _currentService;
            var _currentClient = Славченков_автосервисEntities1.GetContext().Client.ToList();
            ComboClient.ItemsSource = _currentClient;
        }

        private bool TryParseStartTime(string text, out TimeSpan startTime)
        {
            string[] formats = { @"h\:mm", @"hh\:mm" };
            return TimeSpan.TryParseExact(
                text.Trim(),
                formats,
                CultureInfo.InvariantCulture,
                out startTime);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (ComboClient.SelectedItem == null)
                errors.AppendLine("Укажите ФИО клиента");

            if (StartDate.SelectedDate == null)
                errors.AppendLine("Укажите дату услуги");

            TimeSpan startTime = TimeSpan.Zero;
            if (string.IsNullOrWhiteSpace(TBStart.Text))
            {
                errors.AppendLine("Укажите время начала услуги");
            }
            else if (!TryParseStartTime(TBStart.Text, out startTime))
            {
                errors.AppendLine("Укажите корректное время начала в формате ЧЧ:ММ (от 00:00 до 23:59)");
            }

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            _currentClientService.ClientID = ((Client)ComboClient.SelectedItem).ID;
            _currentClientService.ServiceID = _currentService.ID;
            _currentClientService.StartTime = StartDate.SelectedDate.Value.Date + startTime;

            if (_currentClientService.ID == 0)
                Славченков_автосервисEntities1.GetContext().ClientService.Add(_currentClientService);

            try
            {
                Славченков_автосервисEntities1.GetContext().SaveChanges();
                MessageBox.Show("информация сохранена");
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void TBStart_TextChanged(object sender, TextChangedEventArgs e)
        {
            string s = TBStart.Text.Trim();
            if (s.Length < 4 || !s.Contains(":"))
            {
                TBEnd.Text = "";
                return;
            }

            if (!TryParseStartTime(s, out TimeSpan startTime))
            {
                string[] parts = s.Split(':');
                if (parts.Length == 2 && parts[1].Length < 2)
                    TBEnd.Text = "";
                else
                    TBEnd.Text = "Недопустимое время";
                return;
            }

            int sum = (int)startTime.TotalMinutes + _currentService.Duration;
            TimeSpan endTime = TimeSpan.FromMinutes(sum);
            TBEnd.Text = endTime.ToString(@"hh\:mm");
        }

        private void TBStart_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (string.IsNullOrEmpty(e.Text) || (!char.IsDigit(e.Text[0]) && e.Text != ":"))
                e.Handled = true;
            else if (e.Text == ":" && TBStart.Text.Contains(":"))
                e.Handled = true;
        }
    }
}
