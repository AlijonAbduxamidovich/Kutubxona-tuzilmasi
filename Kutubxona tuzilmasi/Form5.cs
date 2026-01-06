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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string Book_name = updateText(textBox2.Text.Trim());
            string Book_genre = updateText(textBox3.Text.Trim());
            int venue_id = int.Parse(comboBox1.Text.Trim().Split(',')[0]);
            int category_id = int.Parse(comboBox2.Text.Trim().Split(',')[0]);
           
            if (textBox2.Text != "" && textBox3.Text != "" && comboBox1.Text != "" && comboBox2.Text != "" )
            {
                Books booksOB = new Books(Book_name,Book_genre,venue_id,category_id);
                ControlBook controlBook = new ControlBook();

                if (controlBook.InsertUser(booksOB))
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
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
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

        private void Form5_Load(object sender, EventArgs e)
        {
            UploadDataToDataGridView();
            DataTable[] d = new DataTable[2];
            GetData f = new GetData();
            d[0] = f.GetdataForForm5_1();
            d[1] = f.GetdataForForm5_2();

            for(int i=0; i < d[0].Rows.Count; i++)
            {
                comboBox1.Items.Add(d[0].Rows[i]["id"] + "," + d[0].Rows[i]["venue_name"]) ;
            }

            for (int i = 0; i < d[1].Rows.Count; i++)
            {
                comboBox2.Items.Add(d[1].Rows[i]["id"] + "," + d[1].Rows[i]["name"]);
            }


        }
        public void UploadDataToDataGridView()
        {
          ControlBook   Controlbook = new ControlBook();
            dataGridView1.DataSource = Controlbook.GetdataBooks();
            dataGridView1.Columns["id"].Width = 50;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["id"].FormattedValue.ToString();
                textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["Book_name"].FormattedValue.ToString();
                textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells["Book_genre"].FormattedValue.ToString();
                comboBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["Venue_id"].FormattedValue.ToString();
                comboBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["cat_id"].FormattedValue.ToString();
               
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int id  = int.Parse (textBox1.Text);
            string Book_name = updateText(textBox2.Text.Trim());
            string Book_genre = updateText(textBox3.Text.Trim());
            int venue_id = int.Parse(comboBox1.Text.Trim().Split(',')[0]);
            int category_id = int.Parse(comboBox2.Text.Trim().Split(',')[0]);

            if (textBox2.Text != "" && textBox3.Text != "" && comboBox1.Text != "" && comboBox2.Text != "")
            {
                Books booksOB = new Books(id,Book_name, Book_genre, venue_id, category_id);
                ControlBook controlBook = new ControlBook();

                if (controlBook.UpdateBooks(booksOB))
                {
                    MessageBox.Show("malumotlar yangilandi ");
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
                    ControlBook controlBook = new ControlBook();
                    if (controlBook.DeleteData(id))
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
            textboxclear();
            textBox9.Text = "";
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string keyText = textBox9.Text.Trim();
            if (keyText != "")
            {
                ControlBook Controlbook = new ControlBook();
                dataGridView1.DataSource = Controlbook.searchData(keyText);
                dataGridView1.Columns["id"].Width = 50;
            }
            else
            {
                MessageBox.Show("Qidiruv maydoni bo'sh bo'lmasligi kerak !");
            }
        }
    }
}
