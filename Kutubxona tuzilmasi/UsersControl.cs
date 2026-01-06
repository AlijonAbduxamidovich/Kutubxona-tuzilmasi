using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;

namespace Kutubxona_tuzilmasi
{
    internal class UsersControl:ConnectDB 
    {
        public  bool InsertUser(users user)
        {
            int e = 0;
            SqlText = "insert into Users values('"+user.name+"','"+user.password_id+"','"+user.user_uddress+"','"+user.phone_number+"',"+user.age+",'"+user.login+"','"+user.parol+"','"+user.rol+"');";
            try
            {
                cmd = new SqlCommand(SqlText,conn);
                e = cmd.ExecuteNonQuery();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            if(e == 0)
            {
                return false;
            }
            return true;
        }

        public bool Updateusers(users user)
        {
            int e = 0;
            SqlText = "update Users set User_name='"+user.name+"',User_pass_id='"+user.password_id+"',User_uddress='"+user.user_uddress+"',phone_number='"+user.phone_number+"',User_age="+user.age+",Login='"+user.login+"',Parol='"+user.parol+"',Rol='"+user.rol+"' where id = "+user.id+"";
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
            SqlText = "delete Users where id="+id+"";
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

        public DataTable GetdataUsers()
        {
            DataTable dt = new DataTable();
            SqlText = "select * from Users";
            try
            {
                adapter = new SqlDataAdapter(SqlText,conn);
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
            SqlText = "select * from Users where User_name like '%"+keyText+ "%' or User_pass_id like '%"+keyText+ "%' or User_uddress like '%"+keyText+ "%' or phone_number like '%"+keyText+ "%' or user_age like '%"+keyText+ "%' or Login like '%"+keyText+ "%' or Parol like '%"+keyText+"%' or Rol like '%"+keyText+"%'";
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

    public class users
    {
        public int id;
        public string name;
        public string password_id;
        public string user_uddress;
        public string phone_number;
        public int age;
        public string login;
        public string parol;
        public string rol;

        public users(int id, string name, string password_id, string user_uddress, string phone_number, int age, string login, string parol, string rol)
        {
            this.id = id;
            this.name = name;
            this.password_id = password_id;
            this.user_uddress = user_uddress;
            this.phone_number = phone_number;
            this.age = age;
            this.login = login;
            this.parol = parol;
            this.rol = rol;
        }
        public users(string name, string password_id, string user_uddress, string phone_number, int age, string login, string parol, string rol)
        {
            
            this.name = name;
            this.password_id = password_id;
            this.user_uddress = user_uddress;
            this.phone_number = phone_number;
            this.age = age;
            this.login = login;
            this.parol = parol;
            this.rol = rol;
        }
    }
}
