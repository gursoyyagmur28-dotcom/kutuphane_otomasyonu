using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kütüphane_otomasyonu
{
    public partial class Form1 : Form
    {
        SqlConnection baglan = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=KutuphaneDB;Integrated Security=True;");
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            baglan.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM kitaplar" , baglan);
            DataTable tablo = new DataTable();
            da.Fill(tablo);
            dataGridView1.DataSource = tablo;
            baglan.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            baglan.Open();
            SqlCommand komut = new SqlCommand("INSERT INTO kitaplar (kitapadi,yazar,sayfasayisi) VALUES (@p1,@p2,@p3)",baglan);
            komut.Parameters.AddWithValue("@p1", textBox1.Text);
            komut.Parameters.AddWithValue("@p2", textBox2.Text);
            komut.Parameters.AddWithValue("@p3", Convert.ToInt32(textBox3.Text));
            komut.ExecuteNonQuery();
            baglan.Close();
            MessageBox.Show("Kitap Eklendi");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)

            {
                DialogResult cvp = MessageBox.Show("Bu kaydı silmek istedigine emin misiniz?", "silme onayı ", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (cvp == DialogResult.Yes)
                {
                    int secilenıd = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                    baglan.Open();
                    SqlCommand komut = new SqlCommand("DELETE FROM kitaplar WHERE ıd=@p1", baglan);
                    komut.Parameters.AddWithValue("@p1", secilenıd);
                    komut.ExecuteNonQuery();
                    baglan.Close();
                    MessageBox.Show("kayıt silindi");
                }
            }

            else 
            {

                MessageBox.Show("Tablodan silinecek satırı seçiniz");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            button2.PerformClick();
        }
    }
}
