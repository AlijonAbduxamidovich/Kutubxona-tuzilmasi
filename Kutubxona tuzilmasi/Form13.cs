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
    public partial class Form13 : Form
    {
        public Form13()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int userId = int.Parse(comboBox1.Text.Trim().Split(',')[0]);
            int BookId = int.Parse(comboBox2.Text.Trim().Split(',')[0]);
            DateTime BookingTime = dateTimePicker1.Value;
            DateTime BookingLength = dateTimePicker2.Value;

            if (userId.ToString() != "" && comboBox2.Text != "")
            {
                ordering  orderingOB = new ordering(userId,BookId,BookingTime,BookingLength);
                ControlOrdering controlOrdering = new ControlOrdering();

                if (controlOrdering.InsertUser(orderingOB))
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
            comboBox2.SelectedIndex = 0;
            UploadDataToDataGridView();

           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            this.Hide();    
            form3.ShowDialog();
            this.Close();
        }

        private void Form13_Load(object sender, EventArgs e)
        {
            UploadDataToDataGridView();

            DataTable[] d = new DataTable[2];
            GetData f = new GetData();
            d[1] = f.GetdataForForm11_2();
            d[0] = f.GetdataForForm9_2();


           
            for (int i = 0; i < d[1].Rows.Count; i++)
            {
                comboBox1.Items.Add(d[1].Rows[i]["id"] + "," + d[1].Rows[i]["User_name"]);
            }

            for (int i = 0; i < d[0].Rows.Count; i++)
            {
                comboBox2.Items.Add(d[0].Rows[i]["id"] + "," + d[0].Rows[i]["Book_name"]);
            }
        }
        public void UploadDataToDataGridView()
        {
            ControlOrdering Controlordering = new ControlOrdering();
            dataGridView1.DataSource = Controlordering.GetdataOrdering();
            dataGridView1.Columns["id"].Width = 50;
        }
        public int findInd(string s)
        {
            for(int i = 0;i < comboBox1.Items.Count;i++)
            {
                if (comboBox1.Items[i].ToString().Contains(s))
                {
                    return i;
                }
            }
            return -1;
        }
        public int findInd2(string s)
        {
            for (int i = 0; i < comboBox2.Items.Count; i++)
            {
                if (comboBox2.Items[i].ToString().Contains(s))
                {
                    return i;
                }
            }
            return -1;
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["id"].FormattedValue.ToString();
             string a =  dataGridView1.Rows[e.RowIndex].Cells["User_name"].FormattedValue.ToString();
            comboBox1.SelectedIndex = findInd(a);
            a =  comboBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["Book_name"].FormattedValue.ToString();
             comboBox2.SelectedIndex = findInd2(a);
            dateTimePicker1.Text = dataGridView1.Rows[e.RowIndex].Cells["Booking_time"].FormattedValue.ToString();
            dateTimePicker2.Text = dataGridView1.Rows[e.RowIndex].Cells["Booking_length"].FormattedValue.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {   int id = int.Parse(textBox1.Text);
            int userId = int.Parse(comboBox1.Text.Trim().Split(',')[0]);
            int BookId = int.Parse(comboBox2.Text.Trim().Split(',')[0]);
            DateTime BookingTime = dateTimePicker1.Value;
            DateTime BookingLength = dateTimePicker2.Value;

            if (comboBox1.Text != "" && comboBox2.Text != ""&& textBox1.Text!="")
            {
                ordering orderingOB = new ordering(id,userId, BookId, BookingTime, BookingLength);
                ControlOrdering controlOrdering = new ControlOrdering();

                if (controlOrdering.UpdateCategory(orderingOB))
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
            if(textBox1.Text != "")
            {
                int id = int.Parse(textBox1.Text.Trim());

                DialogResult dr = MessageBox.Show("Element o'chirilsinmi ?", "O'chirish", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    ControlOrdering controlOrdering = new ControlOrdering();
                    if (controlOrdering.DeleteData(id))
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
                ControlOrdering Controlordering = new ControlOrdering();
                dataGridView1.DataSource = Controlordering.searchData(keyText);
                dataGridView1.Columns["id"].Width = 50;
            }
            else
            {
                MessageBox.Show("Qidiruv maydoni bo'sh bo'lmasligi kerak !");
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            ControlOrdering Controlordering = new ControlOrdering();
            dataGridView1.DataSource = Controlordering.searchUser();
            dataGridView1.Columns["id"].Width = 50;
        }
    }
}
