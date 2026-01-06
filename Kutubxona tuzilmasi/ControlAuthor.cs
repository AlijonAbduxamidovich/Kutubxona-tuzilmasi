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
    internal class ControlAuthor:ConnectDB
    {
        public bool InsertUser(author A)
        {
            int e = 0;
            SqlText = "insert into Author values('"+A.name+"' ,'"+A.author_birthday+"','"+A.author_desc+"');";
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
        public bool UpdateAuthor(author a)
        {
            int e = 0;
            SqlText = "update Author set Author_name='"+a.name+"',Author_birthday= '"+a.author_birthday+"',Author_desc='"+a.author_desc+"'  where id = " +a.id + "";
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
            SqlText = "delete Author where id=" + id + "";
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
        public DataTable GetdataAuthor()
        {
            DataTable dt = new DataTable();
            SqlText = "select * from Author";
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
        public DataTable searchData(string keyText)
        {
            DataTable dt = new DataTable();
            SqlText = "select * from Author where Author_name like '%" + keyText + "%' or Author_birthday like '%" + keyText + "%' or Author_desc like '%" + keyText + "%' ";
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

    public class author
    {
        public int id;
        public string name;
        public DateTime author_birthday;
        public string author_desc;

        public author(int id, string name,DateTime  author_birthday,string aouthor_desc)
        {
            this.id = id;
            this.name = name;
            this.author_birthday = author_birthday;
            this.author_desc = aouthor_desc;

        }
        public author( string name, DateTime author_birthday, string aouthor_desc)
        {
           
            this.name = name;
            this.author_birthday = author_birthday;
            this.author_desc = aouthor_desc;

        }
    }
}
