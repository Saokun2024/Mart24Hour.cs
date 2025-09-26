using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdminFrm
{
    public partial class frmQty : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DB_Connection dbcon = new DB_Connection();
        SqlDataReader dr;
        string stitle = "Simple Product List";
        private int qty;
        private string pcode;
        private double price;
        private string transNo;
        frmPOS fpos;
        public frmQty(frmPOS frmpos)
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            fpos = frmpos;
        }
        public void ProductDetails(string pcode, double price, string transNo,int qty)
        {
            this.pcode = pcode;
            this.price = price;
            this.transNo = transNo;
            this.qty = qty;
        }
        private void frmQty_Load(object sender, EventArgs e)
        {
            
        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar == 13) && (txtQty.Text != string.Empty))
            {
                string id = "";
                bool found = false;
                int cart_qty=0;
               
                cn.Open();
                cm = new SqlCommand("select * from tbl_Cart where transNo = @transNo and pcode=@pcode", cn);
                cm.Parameters.AddWithValue("@transNo", fpos.lblTransNo.Text);
                cm.Parameters.AddWithValue("@pcode", pcode);
                dr = cm.ExecuteReader();
                dr.Read();
                if (dr.HasRows) 
                {
                    found = true;
                    id = dr["id"].ToString();
                    cart_qty = int.Parse(dr["qty"].ToString());
                }
                else { found = false; }
                dr.Close();
                cn.Close();

                if(found == true)
                {
                    if (qty<(int.Parse(txtQty.Text)+cart_qty))
                    {
                        MessageBox.Show("Unable to proceed. Remain qty on hand is: "+qty, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    cn.Open();
                    cm = new SqlCommand("update tbl_Cart set qty = (qty+"+int.Parse(txtQty.Text)+ ")where id = '"+ id +"'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    fpos.txtSearch.Clear();
                    fpos.Focus();
                    fpos.LoadCart();
                    this.Dispose();
                }
                else
                {
                    if (qty<int.Parse(txtQty.Text))
                    {
                        MessageBox.Show("Unable to proceed. Remain qty on hand is: "+qty, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtQty.Focus();
                        return;
                    }

                    cn.Open();
                    cm = new SqlCommand("insert into tbl_Cart(transNo, pcode, price, qty, sdate,cashier)values(@transNo, @pcode, @price, @qty, @sdate,@cashier)", cn);
                    cm.Parameters.AddWithValue("@transNo", transNo);
                    cm.Parameters.AddWithValue("@pcode", pcode);
                    cm.Parameters.AddWithValue("@price", price);
                    cm.Parameters.AddWithValue("@qty", double.Parse(txtQty.Text));
                    cm.Parameters.AddWithValue("@sdate", DateTime.Now);
                    cm.Parameters.AddWithValue("@cashier", fpos.lblUser.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    fpos.txtSearch.Clear();
                    fpos.Focus();
                    fpos.LoadCart();
                    this.Dispose();
                }
            }
        }

        private void txtQty_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
