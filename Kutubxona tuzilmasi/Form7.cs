using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Kutubxona_tuzilmasi
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string name = updateText(textBox2.Text.Trim());
            string Venue_uddress = updateText(textBox3.Text.Trim());
            string library_uddress = updateText(textBox4.Text.Trim());
            
            if (textBox2.Text != "" && textBox3.Text != "" && textBox4.Text != "")
            {
                venue  venueOB = new venue(name, Venue_uddress,library_uddress);
                ControllVenue  Controlvenue = new ControllVenue();

                if (Controlvenue .InsertUser(venueOB))
                {
                    MessageBox.Show("malumotlar bazaga kiritildi");
                    textboxclear();
                }
                else
                {
                    MessageBox.Show("malumotlar bazaga kiritilmadi !");
                }
            }
            else
            {
                MessageBox.Show("Barcha malumotlarni to'ldirish shart !");
            }

        }
        public void textboxclear()
        {
            textBox2.Text = "";
            textBox1.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            UploadDataToDataGridView();
            
        }
        public string updateText(string text)
        {
            string result = "";

            for (int i = 0; i < text.Length; i++)
            {

                if (text.Substring(i, 1) == "'")
                {
                    result += text.Substring(i, 1);
                }
                result += text.Substring(i, 1);
            }
            return result;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            this.Hide();
            form3.ShowDialog();
            this.Close();
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            UploadDataToDataGridView();
        }
        public void UploadDataToDataGridView()
        {
            ControllVenue ControlVenue = new ControllVenue();
            dataGridView1.DataSource = ControlVenue.GetdataVenue();
            dataGridView1.Columns["id"].Width = 50;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["id"].FormattedValue.ToString();
                textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["venue_name"].FormattedValue.ToString();
                textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells["venue_address"].FormattedValue.ToString();
                textBox4.Text = dataGridView1.Rows[e.RowIndex].Cells["Library_address"].FormattedValue.ToString();
               

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {   
            int id  = int.Parse(textBox1.Text);
            string name = updateText(textBox2.Text.Trim());
            string Venue_uddress = updateText(textBox3.Text.Trim());
            string library_uddress = updateText(textBox4.Text.Trim());

            if (textBox2.Text != "" && textBox3.Text != "" && textBox4.Text != "")
            {
                venue venueOB = new venue(id,name, Venue_uddress, library_uddress);
                ControllVenue Controlvenue = new ControllVenue();

                if (Controlvenue.UpdateVenue(venueOB))
                {
                    MessageBox.Show("malumotlar yangilandi");
                    textboxclear();
                }
                else
                {
                    MessageBox.Show("malumotlar yangilanmadi !");
                }
            }
            else
            {
                MessageBox.Show("Barcha malumotlarni to'ldirish shart !");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                int id = int.Parse(textBox1.Text.Trim());

                DialogResult dr = MessageBox.Show("Element o'chirilsinmi ?", "O'chirish", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    ControllVenue controllVenue = new ControllVenue();
                    if (controllVenue.DeleteData(id))
                    {
                        MessageBox.Show("Element O'chirildi.");
                    }
                    else
                    {
                        MessageBox.Show("Element o'chirilmadi ! ");
                    }
                }
                textboxclear();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox9.Text = "";
            textboxclear();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string keyText = textBox9.Text.Trim();
            if (keyText != "")
            {
                ControllVenue ControlVenue = new ControllVenue();
                dataGridView1.DataSource = ControlVenue.searchData(keyText);
                dataGridView1.Columns["id"].Width = 50;
            }
            else
            {
                MessageBox.Show("Qidiruv maydoni bo'sh bo'lmasligi kerak !");
            }
        }
    }
}
