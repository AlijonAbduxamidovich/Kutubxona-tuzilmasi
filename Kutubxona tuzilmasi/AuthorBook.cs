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
    internal class AuthorBook:ConnectDB
    {
        public bool InsertUser(authorBook A)
        {
            int e = 0;
            SqlText = "insert into Author_Books values ("+A.Author_id +","+A.Book_id+");";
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

        public DataTable GetdataAuthorBook()
        {
            DataTable dt = new DataTable();
            SqlText = "select * from Author_Books";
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
        public bool UpdateBooks(authorBook a)
        {
            int e = 0;
            SqlText = "update Author_Books set Author_id="+a.Author_id+",Book_id="+a.Book_id+"  where id = " + a.id + "";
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
            SqlText = "delete Author_Books where id=" + id + "";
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
            SqlText = "select * from Author_Books where Author_id like '%" + keyText + "%' or Book_id like '%" + keyText + "%'";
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

    public class authorBook
    {
        public int id;
        public int Author_id;
        public int Book_id;
       

        public authorBook(int id, int Author_id,int Book_id)
        {
            this.id = id;
            this.Author_id = Author_id;
            this.Book_id = Book_id;
        }

        public authorBook( int Author_id, int Book_id)
        {
           
            this.Author_id = Author_id;
            this.Book_id = Book_id;
        }

    }
}
