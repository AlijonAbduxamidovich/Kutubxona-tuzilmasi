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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // userlogin check
            string Ulogin = textBox1.Text.Trim();
            string Upassword = textBox2.Text.Trim();

            Userlogin userlogin = new Userlogin(Ulogin, Upassword);
           
           

            if (Userlogin.isLogin)
            { 
                Form3 form3 = new Form3();
                form3.labelUpdate(Ulogin, Upassword);
                this.Hide();
                form3.ShowDialog();
                this.Close();
            }

            else
            {
                MessageBox.Show("Parol yoki Login xato");
                textBox1.Text = "";
                textBox2.Text = "";
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            
        }
        
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
