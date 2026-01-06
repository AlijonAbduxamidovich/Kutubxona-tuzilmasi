using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kutubxona_tuzilmasi
{
    internal class GetData:ConnectDB
    {
        // asosiy oyndagi labellar uchun 
        public DataTable GetdataForLabel(string login, string parol)
        {
            DataTable dt = new DataTable();
            SqlText = "select User_name,Rol from Users where Login = '"+login+"' and Parol='"+parol+"'";
            try
            {
                adapter = new SqlDataAdapter(SqlText, conn);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return dt;
        }

        public DataTable GetdataForForm5_1()
        {
            DataTable dt = new DataTable();
            SqlText = "select id,venue_name from Venue";
            try
            {
                adapter = new SqlDataAdapter(SqlText, conn);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return dt;
        }

        public DataTable GetdataForForm5_2()
        {
            DataTable dt = new DataTable();
            SqlText = "select id,name from Category";
            try
            {
                adapter = new SqlDataAdapter(SqlText, conn);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return dt;
        }
        public DataTable GetdataForForm9_1()
        {
            DataTable dt = new DataTable();
            SqlText = "select id,Author_name from Author";
            try
            {
                adapter = new SqlDataAdapter(SqlText, conn);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return dt;
        }
        public DataTable GetdataForForm9_2()
        {
            DataTable dt = new DataTable();
            SqlText = "select id,Book_name from Books";
            try
            {
                adapter = new SqlDataAdapter(SqlText, conn);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return dt;
        }

        public DataTable GetdataForForm10()
        {
            DataTable dt = new DataTable();
            SqlText = "select id,Book_name from Books";
            try
            {
                adapter = new SqlDataAdapter(SqlText, conn);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return dt;
        }

        public DataTable GetdataForForm11_1()
        {
            DataTable dt = new DataTable();
            SqlText = "select id,book_id from Gift";
            try
            {
                adapter = new SqlDataAdapter(SqlText, conn);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return dt;
        }

        public DataTable GetdataForForm11_1_1(int id)
        {
            DataTable dt = new DataTable();
            SqlText = "select Book_name from Books where id = " + id + "";
            try
            {
                adapter = new SqlDataAdapter(SqlText, conn);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return dt;
        }

        public DataTable GetdataForForm11_2()
        {
            DataTable dt = new DataTable();
            SqlText = "select id,User_name from Users";
            try
            {
                adapter = new SqlDataAdapter(SqlText, conn);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return dt;
        }
    }
}
