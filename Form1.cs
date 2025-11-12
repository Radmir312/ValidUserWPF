using System;
using System.Drawing;
using System.Windows.Forms;
using Zachetdll;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {
        private TextBox txtFullName, txtAge, txtPhone, txtEmail;
        private Button btnSave, btnShowUsers;
        private Label lblFullName, lblAge, lblPhone, lblEmail;

        public Form1()
        {
            InitializeComponent();
            SetupForm();
            CreateControls();
        }

        private void SetupForm()
        {
            this.Text = "Регистрация пользователя";
            this.Size = new Size(400, 250);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
        }

        private void CreateControls()
        {
            // Создаем подписи
            lblFullName = new Label { Text = "ФИО:", Location = new Point(20, 20), Size = new Size(80, 20) };
            lblAge = new Label { Text = "Возраст:", Location = new Point(20, 50), Size = new Size(80, 20) };
            lblPhone = new Label { Text = "Телефон:", Location = new Point(20, 80), Size = new Size(80, 20) };
            lblEmail = new Label { Text = "Email:", Location = new Point(20, 110), Size = new Size(80, 20) };

            // Создаем поля ввода
            txtFullName = new TextBox { Location = new Point(100, 20), Size = new Size(200, 20) };
            txtAge = new TextBox { Location = new Point(100, 50), Size = new Size(80, 20) };
            txtPhone = new TextBox { Location = new Point(100, 80), Size = new Size(120, 20), Text = "+7 9" };
            txtEmail = new TextBox { Location = new Point(100, 110), Size = new Size(150, 20) };

            // Создаем кнопки
            btnSave = new Button { Text = "Сохранить", Location = new Point(100, 150), Size = new Size(100, 30) };
            btnShowUsers = new Button { Text = "Показать пользователей", Location = new Point(210, 150), Size = new Size(150, 30) };

            // Подписываемся на события
            btnSave.Click += SaveButtonClick;
            btnShowUsers.Click += ShowUsersClick;

            // Добавляем на форму
            this.Controls.AddRange(new Control[] {
                lblFullName, lblAge, lblPhone, lblEmail,
                txtFullName, txtAge, txtPhone, txtEmail,
                btnSave, btnShowUsers
            });
        }

        private void SaveButtonClick(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string age = txtAge.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();

            // Проверяем валидность
            string errorMessage = ValidateUserData(fullName, age, phone, email);

            if (!string.IsNullOrEmpty(errorMessage))
            {
                MessageBox.Show(errorMessage, "Ошибки валидации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Проверяем на дубликат
            if (UserValidator.UserExists(fullName, phone, email))
            {
                MessageBox.Show("Пользователь с такими данными уже существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Сохраняем
            try
            {
                UserValidator.SaveUser(fullName, age, phone, email);
                MessageBox.Show("Пользователь успешно сохранен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void ShowUsersClick(object sender, EventArgs e)
        {
            var usersForm = new Form
            {
                Text = "Зарегистрированные пользователи",
                Size = new Size(500, 300),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog
            };

            var listView = new ListView
            {
                View = View.Details,
                GridLines = true,
                FullRowSelect = true,
                Size = new Size(450, 200),
                Location = new Point(20, 20)
            };

            listView.Columns.Add("ФИО", 150);
            listView.Columns.Add("Телефон", 120);
            listView.Columns.Add("Email", 150);
            listView.Columns.Add("Возраст", 60);

            var users = UserValidator.GetUsers();
            foreach (var user in users)
            {
                var item = new ListViewItem(user[0]);
                item.SubItems.Add(user[1]);
                item.SubItems.Add(user[2]);
                item.SubItems.Add(user[3]);
                listView.Items.Add(item);
            }

            var closeButton = new Button { Text = "Закрыть", Size = new Size(80, 30), Location = new Point(200, 230) };
            closeButton.Click += (s, e) => usersForm.Close();

            usersForm.Controls.Add(listView);
            usersForm.Controls.Add(closeButton);
            usersForm.ShowDialog();
        }

        private void ClearForm()
        {
            txtFullName.Text = "";
            txtAge.Text = "";
            txtPhone.Text = "+7 9";
            txtEmail.Text = "";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}