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
    internal class ControllVenue:ConnectDB
    {
        public bool InsertUser(venue Venue)
        {
            int e = 0;
            SqlText = "insert into Venue values('"+Venue.name+"','"+Venue.venue_uddress+"','"+Venue.Library_uddress+"');";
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
        public bool UpdateVenue(venue v)
        {
            int e = 0;
            SqlText = "update Venue set venue_name='" + v.name + "',venue_address='"+v.venue_uddress+"',Library_address='"+v.Library_uddress+"'  where id = " + v.id + "";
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
        public DataTable GetdataVenue()
        {
            DataTable dt = new DataTable();
            SqlText = "select * from Venue";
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
        public bool DeleteData(int id)
        {
            int e = 0;
            SqlText = "delete Venue where id=" + id + "";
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
            SqlText = "select * from Venue where venue_name like '%" + keyText + "%' or venue_address like '%" + keyText + "%' or Library_address like '%" + keyText + "%'";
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
    public class venue
    {
        public int id;
        public string name;
        public string venue_uddress;
        public string Library_uddress;

        public venue(int id, string name,string Venue_uddress,string Library_uddress)
        {
            this.id = id;
            this.name = name;
            this.venue_uddress = Venue_uddress;
            this.Library_uddress = Library_uddress;

        }
        public venue( string name, string Venue_uddress, string Library_uddress)
        {
            
            this.name = name;
            this.venue_uddress = Venue_uddress;
            this.Library_uddress = Library_uddress;

        }
    }
}
