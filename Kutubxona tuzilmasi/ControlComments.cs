using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kutubxona_tuzilmasi
{
    internal class ControlComments:ConnectDB
    {
        public bool InsertUser(comments A)
        {
            int e = 0;
            SqlText = "insert into Comments values ("+A.user_id+","+A.Book_id+",'"+A.text+"')";
            try
            {
                cmd = new SqlCommand(SqlText, conn);
                e = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            if (e == 0)
            {
                return false;
            }
            return true;
        }
        public DataTable GetdataComments()
        {
            DataTable dt = new DataTable();
            SqlText = "select * from Comments";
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
        public bool UpdateComments(comments c)
        {
            int e = 0;
            SqlText = "update Comments set User_id=" + c.user_id + ",Book_id=" + c.Book_id + ",text_='"+c.text+"'  where id = " + c.id + "";
            try
            {
                cmd = new SqlCommand(SqlText, conn);
                e = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            if (e == 0)
            {
                return false;
            }
            return true;
        }
        public bool DeleteData(int id)
        {
            int e = 0;
            SqlText = "delete Comments where id=" + id + "";
            try
            {
                cmd = new SqlCommand(SqlText, conn);
                e = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            if (e == 0)
            {
                return false;
            }
            return true;
        }
        public DataTable searchData(string keyText)
        {
            DataTable dt = new DataTable();
            SqlText = "select * from Comments where User_id like '%" + keyText + "%' or Book_id like '%" + keyText + "%' or text_ like '%" + keyText + "%'";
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

    public class comments
    {
        public int id;
        public int user_id;
        public int Book_id;
        public string text;

        public comments(int id, int user_id, int book_id, string text)
        {
            this.id = id;
            this.user_id = user_id;
            Book_id = book_id;
            this.text = text;
        }

        public comments( int user_id, int book_id, string text)
        {
           
            this.user_id = user_id;
            Book_id = book_id;
            this.text = text;
        }
    }
}
