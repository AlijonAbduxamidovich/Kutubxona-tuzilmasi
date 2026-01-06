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
    internal class ControlReadingTime:ConnectDB
    {
        public bool InsertUser(readingTime A)
        {
            int e = 0;
            SqlText = "insert into Reading_time values ("+A.userId+","+A.BookId+",'"+A.TimeLength+"')";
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

        public DataTable GetdataReadingTime()
        {
            DataTable dt = new DataTable();
            SqlText = "select * from Reading_time";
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
        public bool UpdateReadinTime(readingTime r)
        {
            int e = 0;
            SqlText = "update Reading_time set User_id="+r.userId+",Book_id="+r.BookId+",Time_length='"+r.TimeLength+"'  where id = " + r.id + "";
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
            SqlText = "delete Reading_time where id=" + id + "";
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
            SqlText = "select * from Reading_time where User_id like '%" + keyText + "%' or Book_id like '%" + keyText + "%' or Time_length like '%" + keyText + "%'";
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


    public class readingTime
    {
        public int id;
        public int userId;
        public int BookId;
        public DateTime TimeLength;

        public readingTime(int id,int userId, int bookId, DateTime timeLength)
        {   this.id = id; 
            this.userId = userId;
            this.BookId = bookId;
            this.TimeLength = timeLength;
        }

        public readingTime(int userId, int bookId, DateTime timeLength)
        {
            this.userId = userId;
            BookId = bookId;
            TimeLength = timeLength;
        }
    }
}
