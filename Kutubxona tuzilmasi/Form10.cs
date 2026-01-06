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
    public partial class Form10 : Form
    {
        public Form10()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int Book_id = Convert.ToInt32(comboBox1.Text.Split(',')[0]);
            DateTime  GiftDate = dateTimePicker1.Value;


            if (comboBox1.Text != "" && GiftDate.ToString() != "")
            {
                gift giftOb  = new gift(Book_id, GiftDate);
                ControlGift controlGift = new ControlGift();
                

                if (controlGift.InsertUser(giftOb))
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
            dateTimePicker1.Value = DateTime.Now;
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["id"].FormattedValue.ToString();
                comboBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["book_id"].FormattedValue.ToString();
                dateTimePicker1.Text = dataGridView1.Rows[e.RowIndex].Cells["Gift_date"].FormattedValue.ToString();
                
            }
        }

        private void Form10_Load(object sender, EventArgs e)
        {
            UploadDataToDataGridView();
            DataTable d = new DataTable();
            GetData f = new GetData();
            d = f.GetdataForForm10();
            

            for (int i = 0; i < d.Rows.Count; i++)
            {
                comboBox1.Items.Add(d.Rows[i]["id"] + "," + d.Rows[i]["Book_name"]);
            }

          
        }
        public void UploadDataToDataGridView()
        {
            ControlGift  Controlgift = new ControlGift();
            dataGridView1.DataSource = Controlgift.GetdataGift();
            dataGridView1.Columns["id"].Width = 50;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int id = int.Parse(textBox1.Text);
            int Book_id = Convert.ToInt32(comboBox1.Text);
            DateTime GiftDate = dateTimePicker1.Value;


            if (comboBox1.Text != "" && GiftDate.ToString() != "")
            {
                gift giftOb = new gift(id,Book_id, GiftDate);
                ControlGift controlGift = new ControlGift();


                if (controlGift.UpdateGift(giftOb))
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
                    ControlGift gift = new ControlGift();
                    if (gift.DeleteData(id))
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
                ControlGift Controlgift = new ControlGift();
                dataGridView1.DataSource = Controlgift.searchData(keyText);
                dataGridView1.Columns["id"].Width = 50;
            }
            else
            {
                MessageBox.Show("Qidiruv maydoni bo'sh bo'lmasligi kerak !");
            }
        }
    }
}
