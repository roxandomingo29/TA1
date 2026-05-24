using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Domingo_TA1_Students
{
    public partial class Form1 : Form
    {
        string connStr = "server=localhost;port=3307;user=root;password=;database=TA1_Domingo;";

        public Form1()
        {
            InitializeComponent();
            LoadData();
        }

        void LoadData()
        {
            MySqlConnection conn = new MySqlConnection(connStr);
            conn.Open();
            MySqlDataAdapter adapter = new MySqlDataAdapter("SELECT * FROM students", conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvStudents.DataSource = dt;
            conn.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection(connStr);
            conn.Open();
            string query = "INSERT INTO students (student_name, course, year_level, email) VALUES (@name, @course, @year, @email)";
            MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@name", txtName.Text);
            cmd.Parameters.AddWithValue("@course", txtCourse.Text);
            cmd.Parameters.AddWithValue("@year", txtYearLevel.Text);
            cmd.Parameters.AddWithValue("@email", txtEmail.Text);
            cmd.ExecuteNonQuery();
            conn.Close();
            MessageBox.Show("Student added!");
            LoadData();
            ClearFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a student first!");
                return;
            }
            int id = Convert.ToInt32(dgvStudents.SelectedRows[0].Cells["id"].Value);
            MySqlConnection conn = new MySqlConnection(connStr);
            conn.Open();
            string query = "UPDATE students SET student_name=@name, course=@course, year_level=@year, email=@email WHERE id=@id";
            MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@name", txtName.Text);
            cmd.Parameters.AddWithValue("@course", txtCourse.Text);
            cmd.Parameters.AddWithValue("@year", txtYearLevel.Text);
            cmd.Parameters.AddWithValue("@email", txtEmail.Text);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            conn.Close();
            MessageBox.Show("Student updated!");
            LoadData();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a student first!");
                return;
            }
            int id = Convert.ToInt32(dgvStudents.SelectedRows[0].Cells["id"].Value);
            MySqlConnection conn = new MySqlConnection(connStr);
            conn.Open();
            string query = "DELETE FROM students WHERE id=@id";
            MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            conn.Close();
            MessageBox.Show("Student deleted!");
            LoadData();
            ClearFields();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        void ClearFields()
        {
            txtName.Text = "";
            txtCourse.Text = "";
            txtYearLevel.Text = "";
            txtEmail.Text = "";
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            txtName.Text = dgvStudents.Rows[e.RowIndex].Cells["student_name"].Value.ToString();
            txtCourse.Text = dgvStudents.Rows[e.RowIndex].Cells["course"].Value.ToString();
            txtYearLevel.Text = dgvStudents.Rows[e.RowIndex].Cells["year_level"].Value.ToString();
            txtEmail.Text = dgvStudents.Rows[e.RowIndex].Cells["email"].Value.ToString();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}