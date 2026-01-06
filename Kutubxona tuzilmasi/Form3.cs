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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }
        public void labelUpdate(string user ,string login)
        {
            GetData l = new GetData();
            DataTable a =  l.GetdataForLabel(user, login);

            label5.Text = a.Rows[0]["User_name"].ToString();
            label6.Text = a.Rows[0]["Rol"].ToString();

        }
        private void Form3_Load(object sender, EventArgs e)
        {
           
            Panel_user.Visible = false;
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        int count = 0;
        private void button6_Click(object sender, EventArgs e)
        { 
           
        }

        private void Book_btn_Click(object sender, EventArgs e)
        {
            if (count % 2 == 0)
            {
                panel_Book.Visible = true;
            }
            else
            {
                panel_Book.Visible = false;
            }
            count++;
        }

        int count1 = 0;
        private void User_btn_Click(object sender, EventArgs e)
        {
            if(count1 % 2 == 0)
            {
                Panel_user.Visible = true;
            }
            else
            {
                Panel_user.Visible = false;
            }
            count1++;
        }

        private void users_btn_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            this.Hide();
            form4.ShowDialog();
            this.Close();
        }

        private void books_btn_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            this.Hide();
            form5.ShowDialog();
            this.Close();
        }

        private void Category_btn_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            this.Hide();
            form6.ShowDialog();
            this.Close();
        }

        private void Venue_btn_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            this.Hide();
            form7.ShowDialog();
            this.Close();
        }

        private void author_btn_Click(object sender, EventArgs e)
        {
            Form8 form8 = new Form8();
            this.Hide();
            form8.ShowDialog();
            this.Close();
        }

        private void AuthorBook_btn_Click(object sender, EventArgs e)
        {
            Form9 form9 = new Form9();
            this.Hide();
            form9.ShowDialog();
            this.Close();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form10 form10 = new Form10();
            this.Hide();
            form10.ShowDialog();
            this.Close();
        }

        private void user_Gift_btn_Click(object sender, EventArgs e)
        {
            Form11 form11 = new Form11();
            this.Hide();
            form11.ShowDialog();
            this.Close();
        }

        private void exit_btn_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            this.Hide();
            form3.Close();
            this.Close();
        }

        private void ReadingTime_btn_Click(object sender, EventArgs e)
        {
            Form12 form12 = new Form12();
            this.Hide();
            form12.ShowDialog();
            this.Close();
        }

        private void Ordering_btn_Click(object sender, EventArgs e)
        {
            Form13 form13 = new Form13();
            this.Hide();
            form13.ShowDialog();
            this.Close();
        }

        private void comments_btn_Click(object sender, EventArgs e)
        {
            Form14 form14 = new Form14();
            this.Hide();
            form14.ShowDialog();
            this.Close();
        }
    }
}
