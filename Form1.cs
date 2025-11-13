using System;
using System.Drawing;
using System.Windows.Forms;
using Zachetdll;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void SaveButtonClick(object sender, EventArgs e)
        {
            string fullName = textBox1.Text.Trim();
            string age = textBox2.Text.Trim();
            string phone = textBox3.Text.Trim();
            string email = textBox4.Text.Trim();

            string errorMessage = ValidateUserData(fullName, age, phone, email);

            if (!string.IsNullOrEmpty(errorMessage))
            {
                MessageBox.Show(errorMessage, "Ошибки валидации");
                return;
            }

            if (UserValidator.UserExists(fullName, phone, email))
            {
                MessageBox.Show("Пользователь с такими данными уже существует!");
                return;
            }

            try
            {
                UserValidator.SaveUser(fullName, age, phone, email);
                MessageBox.Show("Успех");
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: ", ex.Message);
            }
        }

        private string ValidateUserData(string fullName, string age, string phone, string email)
        {
            string errors = "";

            var nameCheck = UserValidator.ValidateFullName(fullName);
            if (!nameCheck.isValid) errors += $"ФИО: {nameCheck.error}\n";

            var ageCheck = UserValidator.ValidateAge(age);
            if (!ageCheck.isValid) errors += $"Возраст: {ageCheck.error}\n";

            var phoneCheck = UserValidator.ValidatePhone(phone);
            if (!phoneCheck.isValid) errors += $"Телефон: {phoneCheck.error}\n";

            var emailCheck = UserValidator.ValidateEmail(email);
            if (!emailCheck.isValid) errors += $"Email: {emailCheck.error}\n";

            return errors;
        }

        private void ClearForm()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "+7 9";
            textBox4.Text = "";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}