using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private Npsql(Connetion conn);
        private string connstring =
            "Host=localhost;Username=postgres;Password=postgres;Database=responsi";
        private string sql = "";
        private DataTable dt;

        public Form1()
        {
            InitializeComponent();
        }

        private void EstablishConn
             (string connstring) //polymorphism
        {
            try
            {
                this.connstring = connstring;
                conn = new NpgsqlConnection(connstring);
                conn.Open();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "database tidak terhubung", MessageBox);
            } 
        }
        private void Load_Data()
        {
            try
            {
                connstring = new NpgsqlConnection(connstring);
                connstring.Open();
                sql = "SELECT * FROM proyek";
                cmd = new NpgsqlCommand(sql, connstring);
                dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvProyek.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "database tidak terhubung", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void btn_Insert(object sender, EventArgs e)
        {
            try
            {
                connstring = new NpgsqlConnection(connstring);
                connstring.Open();
                sql  = "SELECT kr_insert(@nama_proyek, @client, @budget)";
                cmd = new NpgsqlCommand(sql, connstring);
                cmd.Parameters.AddWithValue("@nama_proyek", tbNamaProyek.Text);
                cmd.Parameters.AddWithValue("@client", tbClient.Text);
                cmd.Parameters.AddWithValue("@budget", tbBudget.Text);
                if(int.Parse(cmd.ExecuteScalar().ToString()) == 1)
                {
                    MessageBox.Show("Data berhasil ditambahkan", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Load_Data();
                }
                else
                {
                    MessageBox.Show("Data gagal ditambahkan", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btn_Update(object sender, EventArgs e)
        {
            try
            {
                connstring = new NpgsqlConnection(connstring);
                connstring.Open();
                sql = "SELECT kr_update(@id_proyek, @nama_proyek, @client, @budget)";
                cmd = new NpgsqlCommand(sql, connstring);
                cmd.Parameters.AddWithValue("@id_proyek", tbIdProyek.Text);
                cmd.Parameters.AddWithValue("@nama_proyek", tbNamaProyek.Text);
                cmd.Parameters.AddWithValue("@client", tbClient.Text);
                cmd.Parameters.AddWithValue("@budget", tbBudget.Text);
                if (int.Parse(cmd.ExecuteScalar().ToString()) == 1)
                {
                    MessageBox.Show("Data berhasil diubah", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Load_Data();
                }
                else
                {
                    MessageBox.Show("Data gagal diubah", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btn_Delete(object sender, EventArgs e)
        {
            try
            {
                connstring = new NpgsqlConnection(connstring);
                connstring.Open();
                sql = "SELECT kr_delete(@id_proyek)";
                cmd = new NpgsqlCommand(sql, connstring);
                cmd.Parameters.AddWithValue("@id_proyek", tbIdProyek.Text);
                if (int.Parse(cmd.ExecuteScalar().ToString()) == 1)
                {
                    MessageBox.Show("Data berhasil dihapus", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Load_Data();
                }
                else
                {
                    MessageBox.Show("Data gagal dihapus", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

    }