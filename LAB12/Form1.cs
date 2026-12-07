using System.ComponentModel;

namespace LAB12
{
    public partial class Form1 : Form
    {
        private BindingList<Contact> contacts;
        private BindingSource bindingSource;

        private DataGridView dataGridViewContacts;
        private Label labelStatus;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Мои контакты";
            this.ClientSize = new Size(660, 400);

            dataGridViewContacts = new DataGridView();
            dataGridViewContacts.Name = "dataGridViewContacts";
            dataGridViewContacts.Location = new Point(20, 20);
            dataGridViewContacts.Size = new Size(600, 250);
            dataGridViewContacts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewContacts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewContacts.MultiSelect = false;
            dataGridViewContacts.ReadOnly = true;
            dataGridViewContacts.AllowUserToAddRows = false;
            this.Controls.Add(dataGridViewContacts);

            Button buttonAdd = new Button();
            buttonAdd.Text = "Добавить";
            buttonAdd.Location = new Point(20, 290);
            buttonAdd.Size = new Size(100, 30);
            buttonAdd.Click += buttonAdd_Click;
            this.Controls.Add(buttonAdd);

            Button buttonDetails = new Button();
            buttonDetails.Text = "Подробности";
            buttonDetails.Location = new Point(130, 290);
            buttonDetails.Size = new Size(120, 30);
            buttonDetails.Click += buttonDetails_Click;
            this.Controls.Add(buttonDetails);

            Button buttonDelete = new Button();
            buttonDelete.Text = "Удалить";
            buttonDelete.Location = new Point(260, 290);
            buttonDelete.Size = new Size(100, 30);
            buttonDelete.Click += buttonDelete_Click;
            this.Controls.Add(buttonDelete);

            labelStatus = new Label();
            labelStatus.Name = "labelStatus";
            labelStatus.Location = new Point(20, 335);
            labelStatus.AutoSize = true;
            this.Controls.Add(labelStatus);

            contacts = new BindingList<Contact>
            {
                new Contact { Name = "Саша", City = "Гродно", Phone = "+375(33)333-33-33" },
                new Contact { Name = "Женя", City = "Бобруйск", Phone = "+375(29)292-92-92" },
                new Contact { Name = "Лиза", City = "Витебск", Phone = "+375(33)375-37-53" }
            };

            bindingSource = new BindingSource();
            bindingSource.DataSource = contacts;

            dataGridViewContacts.DataSource = bindingSource;

            dataGridViewContacts.Columns["Name"].HeaderText = "Имя";
            dataGridViewContacts.Columns["City"].HeaderText = "Город";
            dataGridViewContacts.Columns["Phone"].HeaderText = "Телефон";

            labelStatus.Text = "Контактов: " + contacts.Count;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            Form2 addForm = new Form2();

            if (addForm.ShowDialog() == DialogResult.OK)
            {
                contacts.Add(addForm.NewContact);
                labelStatus.Text = "Контактов: " + contacts.Count;
            }
        }

        private void buttonDetails_Click(object sender, EventArgs e)
        {
            if (dataGridViewContacts.CurrentRow == null)
            {
                MessageBox.Show(
                    "Выберите контакт в таблице",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            Contact selected = (Contact)dataGridViewContacts.CurrentRow.DataBoundItem;

            MessageBox.Show(
                "Имя: " + selected.Name + "\n" +
                "Город: " + selected.City + "\n" +
                "Телефон: " + selected.Phone,
                "Подробности",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewContacts.CurrentRow == null)
            {
                MessageBox.Show(
                    "Выберите контакт для удаления",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            Contact selected = (Contact)dataGridViewContacts.CurrentRow.DataBoundItem;

            DialogResult result = MessageBox.Show(
                "Удалить контакт \"" + selected.Name + "\"?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                contacts.Remove(selected);
                bindingSource.ResetBindings(false);
                labelStatus.Text = "Контакт удалён. Всего: " + contacts.Count;
            }
        }
    }
}