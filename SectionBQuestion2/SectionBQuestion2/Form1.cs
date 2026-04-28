using SectionBQuestion2.Helpers;
using System;
using System.Text;
using System.Windows.Forms;

namespace SectionBQuestion2
{
    public partial class Form1 : Form
    {
        // Global variable to store age once validated
        private int calculatedAge = 0;

        public Form1()
        {
            InitializeComponent();
            // Populate ComboBox on initialization
            PopulateCitizenshipOptions();
        }

        private void PopulateCitizenshipOptions()
        {
            CitizenComboBox.Items.Add("Citizen");
            CitizenComboBox.Items.Add("Permanent Resident");
            CitizenComboBox.Items.Add("Visitor");
            CitizenComboBox.SelectedIndex = 0;
        }

        private void validateButton_Click(object sender, EventArgs e)
        {
            string id = IdTextBox.Text.Trim();

            if (id.Length == 13)
            {
                try
                {
                    int yearPart = int.Parse(id.Substring(0, 2));
                    int monthPart = int.Parse(id.Substring(2, 2));
                    int dayPart = int.Parse(id.Substring(4, 2));

                    int currentYear = DateTime.Now.Year;
                    int fullYear = (yearPart <= (currentYear % 100)) ? 2000 + yearPart : 1900 + yearPart;

                    DateTime birthDate = new DateTime(fullYear, monthPart, dayPart);

                    calculatedAge = currentYear - birthDate.Year;
                    if (DateTime.Now < birthDate.AddYears(calculatedAge)) calculatedAge--;

                    ValidationText.Text = $"Valid ID. Your age is {calculatedAge}";
                    ValidationText.ForeColor = Color.Green;
                }
                catch
                {
                    ValidationText.Text = "Invalid ID Format.";
                    ValidationText.ForeColor = Color.Red;
                }
            }
            else
            {
                ValidationText.Text = "ID must be 13 digits.";
                ValidationText.ForeColor = Color.Red;
            }
        }

        private void ProfileButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text) || calculatedAge == 0)
            {
                MessageBox.Show("Please validate your ID and enter a name first.");
                return;
            }

            CitizenProfile profile = new CitizenProfile(
                NameTextBox.Text,
                IdTextBox.Text,
                calculatedAge,
                CitizenComboBox.SelectedItem.ToString()
            );

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("--- Citizen Profile ---");
            sb.AppendLine($"Full Name: {profile.FullName}");
            sb.AppendLine($"ID Number: {profile.IdNumber}");
            sb.AppendLine($"Age: {profile.Age}");
            sb.AppendLine($"Status: {profile.CitizenshipStatus}");
            sb.AppendLine($"Timestamp: {DateTime.Now}");

            SummaryBox.Text = sb.ToString();
        }
    }
}