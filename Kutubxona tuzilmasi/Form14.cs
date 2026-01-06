using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kutubxona_tuzilmasi
{
    public partial class Form14 : Form
    {
        public Form14()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int userId = Convert.ToInt32(textBox2.Text.Trim());
            int BookId = Convert.ToInt32(textBox3.Text.Trim());
            string text = updateText(textBox4.Text.Trim());
            


            if (textBox2.Text != "" && textBox3.Text != "")
            {
                comments commentsOb = new comments(userId, BookId, text);
                ControlComments controlComments = new ControlComments();


                if (controlComments.InsertUser(commentsOb))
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

        private void Form14_Load(object sender, EventArgs e)
        {
            UploadDataToDataGridView();
        }
        public void UploadDataToDataGridView()
        {
            ControlComments Controlcomments = new ControlComments();
            dataGridView1.DataSource = Controlcomments.GetdataComments();
            dataGridView1.Columns["id"].Width = 50;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            this.Hide();
            form3.ShowDialog();
            this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["id"].FormattedValue.ToString();
            textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["User_id"].FormattedValue.ToString();
            textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells["Book_id"].FormattedValue.ToString();
            textBox4.Text = dataGridView1.Rows[e.RowIndex].Cells["text_"].FormattedValue.ToString();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int id = int.Parse(textBox1.Text); 
            int userId = Convert.ToInt32(textBox2.Text.Trim());
            int BookId = Convert.ToInt32(textBox3.Text.Trim());
            string text = updateText(textBox4.Text.Trim());



            if (textBox2.Text != "" && textBox3.Text != ""&&textBox1.Text != "")
            {
                comments commentsOb = new comments(id,userId, BookId, text);
                ControlComments controlComments = new ControlComments();


                if (controlComments.UpdateComments(commentsOb))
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
                    ControlComments controlComments = new ControlComments();
                    if (controlComments.DeleteData(id))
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
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string keyText = textBox9.Text.Trim();
            if (keyText != "")
            {
                ControlComments Controlcomments = new ControlComments();
                dataGridView1.DataSource = Controlcomments.searchData(keyText);
                dataGridView1.Columns["id"].Width = 50;
            }
            else
            {
                MessageBox.Show("Qidiruv maydoni bo'sh bo'lmasligi kerak !");
            }
        }
    }
    
}
