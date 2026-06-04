using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace HotelBookingApp
{
    public partial class Form1 : Form
    {
        private DbHelper db = new DbHelper();

        public Form1()
        {
            InitializeComponent();
            CustomizeInterface();
            LoadCategories();
            LoadAllRooms();
            db.TestConnection();
        }

        private void CustomizeInterface()
        {
            // Настройка формы
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Система бронирования отеля";
            this.Size = new Size(1000, 700);
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Настройка DateTimePicker (используем существующие)
            dtpCheckIn.MinDate = DateTime.Today;
            dtpCheckIn.Value = DateTime.Today;
            dtpCheckIn.Font = new Font("Segoe UI", 10);
            dtpCheckIn.ValueChanged += dtpCheckIn_ValueChanged;

            dtpCheckOut.MinDate = DateTime.Today.AddDays(1);
            dtpCheckOut.Value = DateTime.Today.AddDays(1);
            dtpCheckOut.Font = new Font("Segoe UI", 10);
            dtpCheckOut.ValueChanged += dtpCheckOut_ValueChanged;

            // Настройка ComboBox
            cmbCategories.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategories.Font = new Font("Segoe UI", 10);
            cmbCategories.SelectedIndexChanged += cmbCategories_SelectedIndexChanged;

            // Настройка кнопок
            btnLoadAll.Text = "📋 Все номера";
            btnLoadAll.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnLoadAll.BackColor = Color.FromArgb(52, 152, 219);
            btnLoadAll.ForeColor = Color.White;
            btnLoadAll.FlatStyle = FlatStyle.Flat;
            btnLoadAll.Click += btnLoadAll_Click;

            btnAvailable.Text = "🔍 Свободные номера";
            btnAvailable.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnAvailable.BackColor = Color.FromArgb(46, 204, 113);
            btnAvailable.ForeColor = Color.White;
            btnAvailable.FlatStyle = FlatStyle.Flat;
            btnAvailable.Click += btnAvailable_Click;

            // Настройка DataGridView
            dataGridViewRooms.BackgroundColor = Color.White;
            dataGridViewRooms.BorderStyle = BorderStyle.None;
            dataGridViewRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewRooms.AllowUserToAddRows = false;
            dataGridViewRooms.AllowUserToDeleteRows = false;
            dataGridViewRooms.ReadOnly = true;
            dataGridViewRooms.RowHeadersVisible = false;
            dataGridViewRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewRooms.Font = new Font("Segoe UI", 10);
            dataGridViewRooms.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);

            // Настройка Label
            lblCount.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblCount.ForeColor = Color.FromArgb(52, 73, 94);
        }

        private void LoadCategories()
        {
            cmbCategories.Items.Clear();
            cmbCategories.Items.Add("Все категории");
            cmbCategories.Items.Add("Стандарт");
            cmbCategories.Items.Add("Люкс");
            cmbCategories.Items.Add("Студия");
            cmbCategories.SelectedIndex = 0;
        }

        private void LoadAllRooms()
        {
            DataTable dt = db.GetAllRooms();
            dataGridViewRooms.DataSource = dt;
            FormatDataGridView();
            lblCount.Text = $"🏨 Всего номеров: {dt.Rows.Count}";
        }

        private void LoadAvailableRooms()
        {
            if (dtpCheckOut.Value <= dtpCheckIn.Value)
            {
                MessageBox.Show("Дата выезда должна быть позже даты заезда!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpCheckOut.Value = dtpCheckIn.Value.AddDays(1);
                return;
            }

            DataTable dt = db.GetAvailableRooms(dtpCheckIn.Value, dtpCheckOut.Value);
            dataGridViewRooms.DataSource = dt;
            FormatDataGridView();

            int nights = (dtpCheckOut.Value - dtpCheckIn.Value).Days;
            lblCount.Text = $"🔓 Свободных номеров: {dt.Rows.Count} (на {nights} ночей)";
        }

        private void LoadRoomsByCategory()
        {
            string selected = cmbCategories.SelectedItem.ToString();

            if (selected == "Все категории")
            {
                LoadAllRooms();
            }
            else
            {
                DataTable dt = db.GetRoomsByCategory(selected);
                dataGridViewRooms.DataSource = dt;
                FormatDataGridView();
                lblCount.Text = $"🏷️ Номеров категории '{selected}': {dt.Rows.Count}";
            }
        }

        private void FormatDataGridView()
        {
            if (dataGridViewRooms.Rows.Count > 0)
            {
                if (dataGridViewRooms.Columns.Contains("RoomNumber"))
                {
                    dataGridViewRooms.Columns["RoomNumber"].HeaderText = "№ Номера";
                }

                if (dataGridViewRooms.Columns.Contains("CategoryName"))
                {
                    dataGridViewRooms.Columns["CategoryName"].HeaderText = "Категория";
                }

                if (dataGridViewRooms.Columns.Contains("PricePerNight"))
                {
                    dataGridViewRooms.Columns["PricePerNight"].HeaderText = "Цена за ночь";
                    dataGridViewRooms.Columns["PricePerNight"].DefaultCellStyle.Format = "C";
                    dataGridViewRooms.Columns["PricePerNight"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dataGridViewRooms.Columns["PricePerNight"].Width = 120;
                }

                if (dataGridViewRooms.Columns.Contains("Capacity"))
                {
                    dataGridViewRooms.Columns["Capacity"].HeaderText = "Макс. гостей";
                    dataGridViewRooms.Columns["Capacity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dataGridViewRooms.Columns["Capacity"].Width = 100;
                }

                dataGridViewRooms.RowTemplate.Height = 35;
            }
        }

        // ============ ОБРАБОТЧИКИ ============
        private void btnLoadAll_Click(object sender, EventArgs e)
        {
            LoadAllRooms();
        }

        private void btnAvailable_Click(object sender, EventArgs e)
        {
            LoadAvailableRooms();
        }

        private void cmbCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRoomsByCategory();
        }

        private void dtpCheckIn_ValueChanged(object sender, EventArgs e)
        {
            if (dtpCheckOut.Value <= dtpCheckIn.Value)
            {
                dtpCheckOut.Value = dtpCheckIn.Value.AddDays(1);
            }
        }

        private void dtpCheckOut_ValueChanged(object sender, EventArgs e)
        {
            if (dtpCheckOut.Value <= dtpCheckIn.Value)
            {
                MessageBox.Show("Дата выезда должна быть позже даты заезда!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpCheckOut.Value = dtpCheckIn.Value.AddDays(1);
            }
        }
    }
}