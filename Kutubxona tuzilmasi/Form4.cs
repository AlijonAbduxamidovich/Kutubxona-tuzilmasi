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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
         
                              
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string name = updateText(textBox2.Text.Trim());
            string password_id = updateText(textBox3.Text.Trim());
            string user_uddress = updateText(textBox4.Text.Trim());
            string phone_number = updateText(textBox5.Text.Trim());
            int age = int.Parse(textBox6.Text.Trim());
            string login = updateText(textBox7.Text.Trim());
            string parol = updateText(textBox8.Text.Trim());
            string rol = updateText(comboBox1.SelectedItem.ToString().Trim().Split(',')[0]);

            if(textBox2.Text != "" && textBox3.Text != "" && textBox4.Text != "" && textBox5.Text != "" && textBox6.Text != "" && textBox7.Text != "" && textBox8.Text != "" && comboBox1.SelectedItem.ToString() !="")
            {
                users userOB = new users(name, password_id, user_uddress, phone_number, age,login,parol,rol);
                UsersControl userControl = new UsersControl();

                if (userControl.InsertUser(userOB))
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
            textBox5.Text = "";
            textBox6.Text = "";
            textBox7.Text = "";
            textBox8.Text = "";
            comboBox1.SelectedItem = 0;
            UploadDataToDataGridView();
        }
        public string  updateText(string text)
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

        private void Form4_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("xodim");
            comboBox1.Items.Add("foydalanuvchi");
            comboBox1.SelectedIndex = 0;
            UploadDataToDataGridView();

        }
        public void UploadDataToDataGridView()
        {
            UsersControl userControl = new UsersControl();
            dataGridView1.DataSource = userControl.GetdataUsers();
            dataGridView1.Columns["id"].Width = 50;
            dataGridView1.Columns["Login"].Visible = false;
            dataGridView1.Columns["Parol"].Visible = false;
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
            if(e.RowIndex >= 0)
            {
                textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["id"].FormattedValue.ToString();
                textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["User_name"].FormattedValue.ToString();
                textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells["User_Pass_id"].FormattedValue.ToString();
                textBox4.Text = dataGridView1.Rows[e.RowIndex].Cells["User_uddress"].FormattedValue.ToString();
                textBox5.Text = dataGridView1.Rows[e.RowIndex].Cells["phone_number"].FormattedValue.ToString();
                textBox6.Text = dataGridView1.Rows[e.RowIndex].Cells["user_age"].FormattedValue.ToString();
                textBox7.Text = dataGridView1.Rows[e.RowIndex].Cells["Login"].FormattedValue.ToString();
                textBox8.Text = dataGridView1.Rows[e.RowIndex].Cells["Parol"].FormattedValue.ToString();
                comboBox1.SelectedItem = dataGridView1.Rows[e.RowIndex].Cells["Rol"].FormattedValue.ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int id = int.Parse(textBox1.Text);
            string name = updateText(textBox2.Text.Trim());
            string password_id = updateText(textBox3.Text.Trim());
            string user_uddress = updateText(textBox4.Text.Trim());
            string phone_number = updateText(textBox5.Text.Trim());
            int age = int.Parse(textBox6.Text.Trim());
            string login = updateText(textBox7.Text.Trim());
            string parol = updateText(textBox8.Text.Trim());
            string rol = updateText(comboBox1.SelectedItem.ToString().Trim());

            if (textBox2.Text != "" && textBox3.Text != "" && textBox4.Text != "" && textBox5.Text != "" && textBox6.Text != "" && textBox7.Text != "" && textBox8.Text != "" && comboBox1.SelectedItem.ToString() != "")
            {
                users userOB = new users(id,name, password_id, user_uddress, phone_number, age, login, parol, rol);
                UsersControl userControl = new UsersControl();

                if (userControl.Updateusers(userOB))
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
                    UsersControl userControl = new UsersControl();
                    if (userControl.DeleteData(id))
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
            if(keyText != "")
            {
                UsersControl userControl = new UsersControl();
                dataGridView1.DataSource = userControl.searchData(keyText);
                dataGridView1.Columns["id"].Width = 50;
                dataGridView1.Columns["Login"].Visible = false;
                dataGridView1.Columns["Parol"].Visible = false;
            }
            else
            {
                MessageBox.Show("Qidiruv maydoni bo'sh bo'lmasligi kerak !");
            }

        }
    }
}
