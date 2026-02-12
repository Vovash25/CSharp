using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PersonalDataApp
{
    public partial class Form1 : Form
    {
        private List<Person> records = new List<Person>();
        public Form1()
        {
            InitializeComponent();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(firstNameTextBox.Text) ||
            string.IsNullOrWhiteSpace(lastNameTextBox.Text) ||
            genderComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Wszystkie pola są wymagane.");
                return;
            }

            // Dodanie nowego rekordu
            var person = new Person
            {
                FirstName = firstNameTextBox.Text,
                LastName = lastNameTextBox.Text,
                BirthDate = birthDatePicker.Value,
                Gender = genderComboBox.SelectedItem.ToString()
            };

            records.Add(person);
            UpdateList();
            ClearFields();
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            // Usuwanie zaznaczonego rekordu
            if (recordListBox.SelectedIndex == -1)
            {
                MessageBox.Show("Wybierz rekord do usunięcia.");
                return;
            }

            records.RemoveAt(recordListBox.SelectedIndex);
            UpdateList();
            ClearFields();
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            // Aktualizacja zaznaczonego rekordu
            if (recordListBox.SelectedIndex == -1)
            {
                MessageBox.Show("Wybierz rekord do aktualizacji.");
                return;
            }

            var selectedPerson = records[recordListBox.SelectedIndex];
            selectedPerson.FirstName = firstNameTextBox.Text;
            selectedPerson.LastName = lastNameTextBox.Text;
            selectedPerson.BirthDate = birthDatePicker.Value;
            selectedPerson.Gender = genderComboBox.SelectedItem.ToString();

            UpdateList();
            ClearFields();
        }
        private void UpdateList()
        {
            // Aktualizacja listy wyświetlającej rekordy
            recordListBox.Items.Clear();
            foreach (var person in records)
            {
                recordListBox.Items.Add($"{person.FirstName} {person.LastName} ({person.Gender}) - {person.BirthDate.ToShortDateString()}");
            }
        }

        private void ClearFields()
        {
            // Czyszczenie pól po dodaniu/aktualizacji/usunięciu
            firstNameTextBox.Clear();
            lastNameTextBox.Clear();
            birthDatePicker.Value = DateTime.Now;
            genderComboBox.SelectedIndex = -1;
        }

        private void genderComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Obsługa zmiany płci - może być używane do walidacji lub logiki zależnej od płci.
            // Na przykład możesz zapisać zmianę w obiekcie reprezentującym aktualny rekord użytkownika.
            string selectedGender = genderComboBox.SelectedItem.ToString();
            Console.WriteLine("Wybrano płeć: " + selectedGender);
        }

        private void birthDatePicker_ValueChanged(object sender, EventArgs e)
        {
            // Obsługa zmiany daty urodzenia - może być używane do logiki zależnej od daty.
            DateTime selectedDate = birthDatePicker.Value;
            Console.WriteLine("Wybrano datę urodzenia: " + selectedDate.ToShortDateString());
        }

        private void recordListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (recordListBox.SelectedIndex != -1)
            {
                // Pobranie wybranego rekordu z listy
                var selectedPerson = records[recordListBox.SelectedIndex];

                // Wypełnienie pól danymi wybranego rekordu
                firstNameTextBox.Text = selectedPerson.FirstName;
                lastNameTextBox.Text = selectedPerson.LastName;
                birthDatePicker.Value = selectedPerson.BirthDate;
                genderComboBox.SelectedItem = selectedPerson.Gender;

                Console.WriteLine("Wybrano rekord: " + selectedPerson.FirstName + " " + selectedPerson.LastName);
            }
        }


        public class Person
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public DateTime BirthDate { get; set; }
            public string Gender { get; set; }
        }
    }
}
