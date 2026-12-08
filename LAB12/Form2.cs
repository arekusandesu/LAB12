using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LAB12
{
    public partial class Form2 : Form
    {
        public Contact NewContact { get; private set; }

        private TextBox textBoxName;
        private TextBox textBoxCity;
        private TextBox textBoxPhone;

        public Form2()
        {
            InitializeComponent();

            this.Text = "Добавление контакта";
            this.ClientSize = new Size(360, 220);

            Label labelName = new Label();
            labelName.Text = "Имя:";
            labelName.Location = new Point(20, 20);
            labelName.AutoSize = true;
            this.Controls.Add(labelName);

            textBoxName = new TextBox();
            textBoxName.Name = "textBoxName";
            textBoxName.Location = new Point(120, 20);
            textBoxName.Width = 200;
            this.Controls.Add(textBoxName);

            Label labelCity = new Label();
            labelCity.Text = "Город:";
            labelCity.Location = new Point(20, 60);
            labelCity.AutoSize = true;
            this.Controls.Add(labelCity);

            textBoxCity = new TextBox();
            textBoxCity.Name = "textBoxCity";
            textBoxCity.Location = new Point(120, 60);
            textBoxCity.Width = 200;
            this.Controls.Add(textBoxCity);

            Label labelPhone = new Label();
            labelPhone.Text = "Телефон:";
            labelPhone.Location = new Point(20, 100);
            labelPhone.AutoSize = true;
            this.Controls.Add(labelPhone);

            textBoxPhone = new TextBox();
            textBoxPhone.Name = "textBoxPhone";
            textBoxPhone.Location = new Point(120, 100);
            textBoxPhone.Width = 200;
            this.Controls.Add(textBoxPhone);

            Button buttonOk = new Button();
            buttonOk.Text = "Добавить";
            buttonOk.Location = new Point(120, 140);
            buttonOk.Width = 100;
            buttonOk.Click += buttonOk_Click;
            this.Controls.Add(buttonOk);

            Button buttonCancel = new Button();
            buttonCancel.Text = "Отмена";
            buttonCancel.Location = new Point(230, 140);
            buttonCancel.Width = 90;
            buttonCancel.Click += buttonCancel_Click;
            this.Controls.Add(buttonCancel);
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show(
                    "Введите имя контакта.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }
            if (string.IsNullOrWhiteSpace(textBoxCity.Text))
            {
                MessageBox.Show(
                    "Введите название города.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }
            if (string.IsNullOrWhiteSpace(textBoxPhone.Text))
            {
                MessageBox.Show(
                    "Введите номер телефона.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            NewContact = new Contact
            {
                Name = textBoxName.Text.Trim(),
                City = textBoxCity.Text.Trim(),
                Phone = textBoxPhone.Text.Trim()
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}