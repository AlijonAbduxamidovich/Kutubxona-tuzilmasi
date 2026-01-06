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
    internal class ControlGift:ConnectDB
    {
        public bool InsertUser(gift A)
        {
            int e = 0;
            SqlText = "insert into Gift values("+A.Book_id+",'"+A.giftDate+"');";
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

        public DataTable GetdataGift()
        {
            DataTable dt = new DataTable();
            SqlText = "select * from Gift";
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

        public bool UpdateGift(gift j)
        {
            int e = 0;
            SqlText = "update Gift set book_id="+j.Book_id+",Gift_date='"+j.giftDate+"'  where id = " + j.id + "";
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
            SqlText = "delete Gift where id=" + id + "";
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
            SqlText = "select * from Gift where book_id like '%" + keyText + "%' or Gift_date like '%" + keyText + "%'";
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

    public class gift
    {
        public int id;
        public int Book_id;
        public DateTime giftDate;


        public gift(int id, int Book_id, DateTime giftDate)
        {
            this.id = id;
            this.giftDate = giftDate;
            this.Book_id = Book_id;
        }

        public gift( int Book_id, DateTime giftDate)
        {
           
            this.giftDate = giftDate;
            this.Book_id = Book_id;
        }

    }
}
