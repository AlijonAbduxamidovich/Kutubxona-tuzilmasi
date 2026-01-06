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
    internal class ControlBook:ConnectDB 
    {
        public bool InsertUser(Books book)
        {
            int e = 0;
            SqlText = "insert into Books values('"+book.Book_name+"','"+book.Book_genre+"',"+book.category_id+","+book.Venue_id+");";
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
        public bool UpdateBooks(Books book)
        {
            int e = 0;
            SqlText = "update Books set Book_name='"+book.Book_name+"',Book_genre='"+book.Book_genre+"',Venue_id="+book.Venue_id+",cat_id="+book.category_id+"  where id = " + book.id + "";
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
            SqlText = "delete Books where id=" + id + "";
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
            SqlText = "select * from Books where Book_name like '%" + keyText + "%' or Book_genre like '%" + keyText + "%' or Venue_id like '%" + keyText + "%' or cat_id like '%" + keyText+"%'";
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

        public DataTable GetdataBooks()
        {
            DataTable dt = new DataTable();
            SqlText = "select * from Books";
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

    public class Books
    {
        public int id;
        public string Book_name;
        public string Book_genre;
        public int Venue_id;
        public int category_id;
       

        public Books(int id,string Book_name,string Book_genre,int Venue_id,int category_id)
        {
            this.id = id;
            this.Book_name = Book_name;
            this.Book_genre = Book_genre;
            this.Venue_id = Venue_id;
            this.category_id = category_id;          
        }

        public Books(string Book_name, string Book_genre, int Venue_id, int category_id)
        {     
            this.Book_name = Book_name;
            this.Book_genre = Book_genre;
            this.Venue_id = Venue_id;
            this.category_id = category_id;
        }

    }
}
