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
    public partial class Form11 : Form
    {
        public Form11()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            this.Hide();
            form3.ShowDialog();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int giftId = Convert.ToInt32(comboBox1.Text.Split(',')[0]);
            int UserId = Convert.ToInt32(comboBox2.Text.Trim().Split(',')[0]);


            if (comboBox1.Text != "" && comboBox2.Text != "")
            {
                usergift  usergiftOb = new usergift(giftId,UserId);
                ControlUserGift  controlUserGift = new ControlUserGift();


                if (controlUserGift.InsertUser(usergiftOb))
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

        private void Form11_Load(object sender, EventArgs e)
        {
            UploadDataToDataGridView();

            DataTable[] d = new DataTable[2];
            GetData f = new GetData();
            d[0] = f.GetdataForForm11_1();
            d[1] = f.GetdataForForm11_2();
            

            for (int i = 0; i < d[0].Rows.Count; i++)
            {
                comboBox1.Items.Add(d[0].Rows[i]["id"] + "," + d[0].Rows[i]["book_id"]+ "," + f.GetdataForForm11_1_1(Convert.ToInt32(d[0].Rows[i]["book_id"])).Rows[0]["Book_name"]);
            }

            for (int i = 0; i < d[1].Rows.Count; i++)
            {
                comboBox2.Items.Add(d[1].Rows[i]["id"] + "," + d[1].Rows[i]["User_name"] );
            }
        }
        public void UploadDataToDataGridView()
        {
            ControlUserGift ControlUsergift = new ControlUserGift();
            dataGridView1.DataSource = ControlUsergift.GetdataUserGift();
            dataGridView1.Columns["id"].Width = 50;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["id"].FormattedValue.ToString();
                comboBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["Gift_id"].FormattedValue.ToString();
                comboBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["User_id"].FormattedValue.ToString();

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int id = int.Parse(textBox1.Text); 
            int giftId = Convert.ToInt32(comboBox1.Text.Split(',')[0]);
            int UserId = Convert.ToInt32(comboBox2.Text.Trim().Split(',')[0]);


            if (comboBox1.Text != "" && comboBox2.Text != "")
            {
                usergift usergiftOb = new usergift(id,giftId, UserId);
                ControlUserGift controlUserGift = new ControlUserGift();


                if (controlUserGift.UpdateUserGift(usergiftOb))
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
                    ControlUserGift gift = new ControlUserGift();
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
            textBox9.Text = "";
            textboxclear();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string keyText = textBox9.Text.Trim();
            if (keyText != "")
            {
                ControlUserGift ControlUsergift = new ControlUserGift();
                dataGridView1.DataSource = ControlUsergift.searchData(keyText);
                dataGridView1.Columns["id"].Width = 50;
            }
            else
            {
                MessageBox.Show("Qidiruv maydoni bo'sh bo'lmasligi kerak !");
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
