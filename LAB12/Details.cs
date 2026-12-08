using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LAB12
{
    public partial class Details : Form
    {
        public Details(Contact contact)
        {
            InitializeComponent();
            this.Text = "Подробности";
            this.ClientSize = new Size(390, 130);

            Label labelName = new Label();
            labelName.Text = "Имя: " + contact.Name;
            labelName.Location = new Point(20, 20);
            labelName.AutoSize = true;
            this.Controls.Add(labelName);

            Label labelCity = new Label();
            labelCity.Text = "Город: " + contact.City;
            labelCity.Location = new Point(20, 55);
            labelCity.AutoSize = true;
            this.Controls.Add(labelCity);

            Label labelPhone = new Label();
            labelPhone.Text = "Телефон: " + contact.Phone;
            labelPhone.Location = new Point(20, 90);
            labelPhone.AutoSize = true;
            this.Controls.Add(labelPhone);

        }
    }
}
