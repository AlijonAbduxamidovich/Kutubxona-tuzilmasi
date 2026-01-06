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
    internal class ControlUserGift:ConnectDB
    {
        public bool InsertUser(usergift A)
        {
            int e = 0;
            SqlText = "insert into Users_Gift values("+A.Gift_id+","+A.User_id+")";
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

        public DataTable GetdataUserGift()
        {
            DataTable dt = new DataTable();
            SqlText = "select * from Users_Gift";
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
        public bool UpdateUserGift(usergift u)
        {
            int e = 0;
            SqlText = "update Users_Gift set Gift_id="+u.Gift_id+",User_id="+u.User_id+"  where id = " + u.id + "";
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
            SqlText = "delete Users_Gift where id=" + id + "";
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
            SqlText = "select * from Users_Gift where Gift_id like '%" + keyText + "%' or User_id like '%" + keyText + "%' ";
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

    public class usergift
    {
        public int id;
        public int Gift_id;
        public int User_id;

        public usergift(int id, int gift_id, int user_id)
        {
            this.id = id;
            Gift_id = gift_id;
            User_id = user_id;
        }

        public usergift( int gift_id, int user_id)
        {
           
            Gift_id = gift_id;
            User_id = user_id;
        }

    }
}
