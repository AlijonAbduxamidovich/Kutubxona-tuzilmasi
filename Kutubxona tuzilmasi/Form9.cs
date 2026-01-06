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
    public partial class Form9 : Form
    {
        public Form9()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int Author_id = int.Parse(comboBox1.Text.Trim().Split(',')[0]);
            int Book_id = int.Parse(comboBox2.Text.Trim().Split(',')[0]);


            if (comboBox1.Text != "" && comboBox2.Text != "" )
            {
                authorBook  authorBookOB = new authorBook(Author_id,Book_id);
                AuthorBook  Authorbook = new AuthorBook();

                if (Authorbook.InsertUser(authorBookOB))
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
            comboBox1.SelectedIndex = 0;
            textBox1.Text = "";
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

        private void Form9_Load(object sender, EventArgs e)
        {
            UploadDataToDataGridView();
            DataTable[] d = new DataTable[2];
            GetData f = new GetData();
            d[0] = f.GetdataForForm9_2();
            d[1] = f.GetdataForForm9_1();

            for (int i = 0; i < d[0].Rows.Count; i++)
            {
                comboBox2.Items.Add(d[0].Rows[i]["id"] + "," + d[0].Rows[i]["Book_name"]);
            }

            for (int i = 0; i < d[1].Rows.Count; i++)
            {
                comboBox1.Items.Add(d[1].Rows[i]["id"] + "," + d[1].Rows[i]["Author_name"]);
            }

        }
        public void UploadDataToDataGridView()
        {
            AuthorBook Controlauthorbook = new AuthorBook();
            dataGridView1.DataSource = Controlauthorbook.GetdataAuthorBook();
            dataGridView1.Columns["id"].Width = 50;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["id"].FormattedValue.ToString();
                comboBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["Author_id"].FormattedValue.ToString();
                comboBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["Book_id"].FormattedValue.ToString();

            }
        }

        private void button2_Click(object sender, EventArgs e)
        { 
            int id = int.Parse(textBox1.Text);
            int Author_id = int.Parse(comboBox1.Text.Trim().Split(',')[0]);
            int Book_id = int.Parse(comboBox2.Text.Trim().Split(',')[0]);


            if (comboBox1.Text != "" && comboBox1.Text != "")
            {
                authorBook authorBookOB = new authorBook(id,Author_id, Book_id);
                AuthorBook Authorbook = new AuthorBook();

                if (Authorbook.UpdateBooks(authorBookOB))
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
                    AuthorBook ControlauthorBook = new AuthorBook();
                    if (ControlauthorBook.DeleteData(id))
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
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
            textboxclear();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string keyText = textBox9.Text.Trim();
            if (keyText != "")
            {
                AuthorBook Controlauthorbook = new AuthorBook();
                dataGridView1.DataSource = Controlauthorbook.searchData(keyText);
                dataGridView1.Columns["id"].Width = 50;
            }
            else
            {
                MessageBox.Show("Qidiruv maydoni bo'sh bo'lmasligi kerak !");
            }
        }
    }
}
