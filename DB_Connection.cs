using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace AdminFrm
{
    public class DB_Connection
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        SqlDataReader dr;
        private double dailySales;
        private int productLine;
        private int stockonhand;
        private int critical;
        public string MyConnection()
        {
            string conn = @"Data Source=SK-PC;Initial Catalog=POS_System;Integrated Security=True;";
            return conn;
        }
        public double DailySales()
        {   string sdate = DateTime.Now.ToShortDateString();
            cn.ConnectionString= MyConnection();
            cn.Open();
            cm = new SqlCommand("select isnull(sum(total),0) as total from tbl_Cart where sdate between'" + sdate + "'and'" + sdate + "'", cn);
            dailySales = Double.Parse(cm.ExecuteScalar().ToString());
            cn.Close();
            return dailySales;
        }
        public double ProductLine()
        {
            cn.ConnectionString= MyConnection();
            cn.Open();
            cm = new SqlCommand("select count(*) from tbl_Product", cn);
            productLine = int.Parse(cm.ExecuteScalar().ToString());
            cn.Close();
            return productLine;
        }
        public double StockOnHand()
        {
            cn.ConnectionString= MyConnection();
            cn.Open();
            cm = new SqlCommand("select isnull(sum(qty),0) as qty from tbl_Product", cn);
            stockonhand = int.Parse(cm.ExecuteScalar().ToString());
            cn.Close();
            return stockonhand;
        }
        public double CriticalItems()
        {
            cn.ConnectionString= MyConnection();
            cn.Open();
            cm = new SqlCommand("select count(*) from vwCriticalItems", cn);
            critical = int.Parse(cm.ExecuteScalar().ToString());
            cn.Close();
            return critical;
        }
        public double GetVal()
        {
            double vat = 0;
            cn.ConnectionString = MyConnection();
            cn.Open();
            cm = new SqlCommand("select * from tbl_Vat", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                vat = Double.Parse(dr["vat"].ToString());
            }
            dr.Close();
            cn.Close();
            return vat;
        }
        public string GetPassWord(string user)
        {
            string password;
            cn.ConnectionString= MyConnection();
            cn.Open();
            cm = new SqlCommand("select * from tbl_User where username = @username", cn);
            cm.Parameters.AddWithValue("@username", user);
            dr = cm.ExecuteReader();
            dr.Read();
            if(dr.HasRows)
            {
                password = dr["password"].ToString();
            }
            else
            {
                password = "";
            }
            dr.Close();
            cn.Close();
            return password;
        }
    }
}
