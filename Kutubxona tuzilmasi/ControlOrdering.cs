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
    internal class ControlOrdering:ConnectDB
    {
        public bool InsertUser(ordering A)
        {
            int e = 0;
            SqlText = "insert into Ordering values("+A.user_id +","+A.book_id+",'"+A.booking_time+"','"+A.booking_length+"')";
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
        public DataTable GetdataOrdering()
        {
            DataTable dt = new DataTable();
            SqlText = " select Ordering.id ,Users.User_name,Books.Book_name,Ordering.Booking_time,Ordering.Booking_length \r\nfrom Ordering \r\nleft join Users on Ordering.User_id = Users.id\r\nleft join Books on Ordering.Book_id = Books.id;";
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
        public bool UpdateCategory(ordering o)
        {
            int e = 0;
            SqlText = "update Ordering set User_id="+o.user_id+",Book_id="+o.book_id+",Booking_time='"+o.booking_time+"',Booking_length='"+o.booking_length+"'  where id = " + o.id + "";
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
            SqlText = "delete Ordering where id=" + id + "";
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
            SqlText = "select * where User_id like '%" + keyText + "%' or Book_id like '%" + keyText + "%' or Booking_time like '%" + keyText + "%' or Booking_length like '%" + keyText + "%' ";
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

        public DataTable searchUser()
        {
            DataTable dt = new DataTable();
            SqlText = "select Ordering.id ,Users.User_name,Books.Book_name,Ordering.Booking_time,Ordering.Booking_length \r\nfrom Ordering \r\nleft join Users on Ordering.User_id = Users.id\r\nleft join Books on Ordering.Book_id = Books.id\r\nwhere Booking_length > '"+DateTime.Now+"'";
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
    
    public class ordering
    {
        public int id;
        public int user_id;
        public int book_id;
        public DateTime booking_time;
        public DateTime booking_length;

        public ordering(int id, int user_id, int book_id, DateTime booking_time, DateTime booking_length)
        {
            this.id = id;
            this.user_id = user_id;
            this.book_id = book_id;
            this.booking_time = booking_time;
            this.booking_length = booking_length;
        }

        public ordering( int user_id, int book_id, DateTime booking_time, DateTime booking_length)
        {
            this.user_id = user_id;
            this.book_id = book_id;
            this.booking_time = booking_time;
            this.booking_length = booking_length;
        }
    }
}
