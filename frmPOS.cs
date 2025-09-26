using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tulpep.NotificationWindow;

namespace AdminFrm
{
    public partial class frmPOS : Form
    {
        string id;
        string price;
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DB_Connection dbcon = new DB_Connection();
        SqlDataReader dr;
        string stitle = "Simple Product List";
        int qty;
        frmSecurity f;

        public frmPOS(frmSecurity frm)
        {
            InitializeComponent();
            lblDate.Text = DateTime.Now.ToLongDateString();
            cn = new SqlConnection(dbcon.MyConnection());
            NotificationCriticalitems();
            this.KeyPreview = true;
            f = frm;
            datagridviewSetup.SetDefaultStyles(dataGridView1);  
        }
        public void NotificationCriticalitems()
        {
            string criticalitems = "";
            cn.Open();
            cm = new SqlCommand("select count(*) from vwCriticalItems", cn);
            string count = cm.ExecuteScalar().ToString();
            cn.Close();

            int i = 0;
            cn.Open();
            cm = new SqlCommand("select * from vwCriticalItems", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
                criticalitems += i +". " + dr["pdesc"].ToString() + Environment.NewLine;

            }
            dr.Close();
            cn.Close();

            PopupNotifier popp = new PopupNotifier();
            popp.Image = Properties.Resources.icons8_error_24;
            popp.TitleText = count + "Critical Items";
            popp.ContentText = criticalitems;
            popp.Popup();

        }
        public void GetTransNo()
        {
            try
            {
                cn.Open();
                string sdate = DateTime.Now.ToString("yyyyMMdd");
                string transno;
                int count;
                cm = new SqlCommand("select top 1 transNo from tbl_Cart where transNo like '" + sdate + "%' order by id desc", cn);
                dr = cm.ExecuteReader();
                dr.Read();
                if (dr.HasRows)
                {
                    transno = dr[0].ToString();
                    count = int.Parse(transno.Substring(8, 4));
                    lblTransNo.Text = sdate + (count + 1);
                }
                else
                {
                    transno = sdate + "1001";
                    lblTransNo.Text = transno;
                }
                dr.Close();
                cn.Close();
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message, stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                return;
            }
            GetTransNo();
            txtSearch.Enabled = true;
            txtSearch.Focus();
        }

        private void txtSearch_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtSearch.Text == string.Empty)
                {
                    return;
                }
                else
                {
                    string _pcode;
                    double _price;
                    int _qty;
                    cn.Open();
                    cm = new SqlCommand("select * from tbl_Product where barcode like '" + txtSearch.Text + "'", cn);
                    dr = cm.ExecuteReader();
                    dr.Read();
                    if (dr.HasRows)
                    {
                        qty = int.Parse(dr["qty"].ToString());
                        _pcode = dr["pcode"].ToString();
                        _price = Double.Parse(dr["price"].ToString());
                        _qty = int.Parse(txtQty.Text);
                        dr.Close();
                        cn.Close();
                        AddTocart(_pcode, _price, _qty);
                    }
                    else
                    {
                        dr.Close();
                        cn.Close();
                    }

                }
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message, stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        private void AddTocart(string _pcode, double _price, int _qty)
        {
            string id = "";
            bool found = false;
            int cart_qty=0;
            cn.Open();
            cm = new SqlCommand("select * from tbl_Cart where transNo = @transNo and pcode=@pcode", cn);
            cm.Parameters.AddWithValue("@transNo", lblTransNo.Text);
            cm.Parameters.AddWithValue("@pcode", _pcode);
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

            if (found == true)
            {
                if (qty<(int.Parse(txtQty.Text)+cart_qty))
                {
                    MessageBox.Show("Unable to proceed. Remain qty on hand is: "+qty, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                  
                }

                cn.Open();
                cm = new SqlCommand("update tbl_Cart set qty = (qty+"+_qty+ ")where id = '"+ id +"'", cn);
                cm.ExecuteNonQuery();
                cn.Close();

                txtSearch.SelectionStart = 0;
                txtSearch.SelectionLength = txtSearch.Text.Length;
                LoadCart();
                this.Dispose();
            }
            else
            {
                if (qty<int.Parse(txtQty.Text))
                {
                    MessageBox.Show("Unable to proceed. Remain qty on hand is: "+qty, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);          

                }

                cn.Open();
                cm = new SqlCommand("insert into tbl_Cart(transNo, pcode, price, qty, sdate,cashier)values(@transNo, @pcode, @price, @qty, @sdate,@cashier)", cn);
                cm.Parameters.AddWithValue("@transNo", lblTransNo.Text);
                cm.Parameters.AddWithValue("@pcode", _pcode);
                cm.Parameters.AddWithValue("@price", _price);
                cm.Parameters.AddWithValue("@qty", _qty);
                cm.Parameters.AddWithValue("@sdate", DateTime.Now);
                cm.Parameters.AddWithValue("@cashier", lblUser.Text);
                cm.ExecuteNonQuery();
                cn.Close();

                txtSearch.SelectionStart = 0;
                txtSearch.SelectionLength = txtSearch.Text.Length;
                LoadCart();
               // this.Dispose();
            }
        }
    
      
        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblDate_Click(object sender, EventArgs e)
        {

        }
        public void GetCartTotal()
        {
            double discount = Double.Parse(lblDiscount.Text);
            double sales = Double.Parse(lblTotal.Text);
            double vat = sales * dbcon.GetVal();
            double vatable = sales - vat;
            lblVat.Text = vat.ToString("#,##0.00");
            lblVatable.Text = vatable.ToString("#,##0.00");
            lblDisplayTotal.Text = sales.ToString("#,##0.00");
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if(lblTransNo.Text == "0000000000") { return; }
            frmLookup frm = new frmLookup(this);
            frm.LoadRecords();
            frm.ShowDialog();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dataGridView1.Columns[e.ColumnIndex].Name;
            if(colName == "Delete")
            {
               if( MessageBox.Show("Remove this item?","Remove Item",MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cn.Open();
                    cm = new SqlCommand("delete from tbl_Cart where id like '"+ dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString() +"'",cn);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Item has been remove successfully ",stitle,MessageBoxButtons.OK,MessageBoxIcon.Information);
                    LoadCart();
                }
            }
            else if (colName == "colAdd")
            {
                int i = 0;
                cn.Open();
                cm = new SqlCommand("select Sum(qty) as qty from tbl_Product where pcode like '"+dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString()+"' group by pcode", cn);
                i = int.Parse(cm.ExecuteScalar().ToString());
                cn.Close();
                if (int.Parse(dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString()) < i)
                {
                    cn.Open();
                    cm = new SqlCommand("update tbl_Cart set qty = qty + " + int.Parse(txtQty.Text) + " where transNo like  '" + lblTransNo.Text +"'and pcode like '"+dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString()+"'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    LoadCart();
                }
                else
                {
                    MessageBox.Show("Remaining qty on hand is"+i+"!", "Out of Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else if (colName == "colRemove")
            {
                int i = 0;
                cn.Open();
                cm = new SqlCommand("select Sum(qty) as qty from tbl_Cart where pcode like '"+dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString()+"'and transNo like'"+lblTransNo.Text+"' group by transNo, pcode", cn);
                i = int.Parse(cm.ExecuteScalar().ToString());
                cn.Close();
                if (i>1)
                {
                    cn.Open();
                    cm = new SqlCommand("update tbl_Cart set qty = qty - " + int.Parse(txtQty.Text) + " where transNo like  '" + lblTransNo.Text +"'and pcode like '"+dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString()+"'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    LoadCart();
                }
                else
                {
                    MessageBox.Show("Remaining qty on cart is"+i+"!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
        }
        public void LoadCart()
        {
            try
            {
                Boolean hasrecord = false;
                int i = 0;
                double total = 0;
                double discount = 0;
                dataGridView1.Rows.Clear();
                cn.Open();
                cm = new SqlCommand("select c.id, c.pcode, p.pdesc, c.price, c.qty, c.disc, c.total from tbl_Cart as c inner join tbl_Product as p on c.pcode = p.pcode where transNo like '" + lblTransNo.Text + "' and status like'Pending'", cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    total += Double.Parse(dr["total"].ToString());
                    discount += Double.Parse(dr["disc"].ToString());
                    i++;
                    dataGridView1.Rows.Add(i, dr["id"].ToString(), dr["pcode"].ToString(), dr["pdesc"].ToString(), dr["price"].ToString(), dr["qty"].ToString(), dr["disc"].ToString(), Double.Parse(dr["total"].ToString()).ToString("#,##0.00"));
                    hasrecord = true;
                }
                lblTotal.Text = total.ToString("#,##0.00");
                lblDiscount.Text = discount.ToString("#,##0.00");
                dr.Close();
                cn.Close();
                GetCartTotal();
                if (hasrecord == true)
                {
                    btnDiscount.Enabled = true;
                    btnSettle.Enabled = true;
                    btnCancel.Enabled= true;
                }
                else
                {
                    btnDiscount.Enabled = false;
                    btnSettle.Enabled = false;
                    btnCancel.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message, stitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDisount_Click(object sender, EventArgs e)
        {
            frmDiscount frm = new frmDiscount(this);
            frm.lblID.Text = id;
            frm.txtPrice.Text = price;
            frm.ShowDialog();

        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            int i = dataGridView1.CurrentRow.Index;
            id = dataGridView1[1, i].Value.ToString();
            price = dataGridView1[7,i].Value.ToString();    
        }

        private void lblTime_Click(object sender, EventArgs e)
        {
            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("hh:mm:ss tt");
            lbl_Date.Text = DateTime.Now.ToLongDateString();
        }

        private void lbl_Date_Click(object sender, EventArgs e)
        {

        }

        private void btnSettle_Click(object sender, EventArgs e)
        {
            frmSettle frm = new frmSettle(this);
            frm.txtSales.Text = lblDisplayTotal.Text;
            frm.ShowDialog();
        }
        private void btnSale_Click(object sender, EventArgs e)
        {
            frmSoldItems frm = new frmSoldItems();
            frm.dt1.Enabled = false;
            frm.dt2.Enabled = false;
            frm.cbCashier.Enabled = false;
            frm.sUser = lblUser.Text;
            frm.cbCashier.Text = lblUser.Text;
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                MessageBox.Show("Unable to logout , Please cancel the transaction!","Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if(MessageBox.Show("Do you want to logout?","Logout",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)==DialogResult.Yes)
                {
                this.Hide();
                frmSecurity frm = new frmSecurity();
                frm.ShowDialog();
                }
        }

        private void frmPOS_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.F1)
            {
                btnNew_Click(sender,e);
            }
           else if (e.KeyCode == Keys.F2)
            {
                btnSearch_Click(sender, e);
            }
            else if (e.KeyCode == Keys.F3)
            {
                btnDisount_Click(sender, e);
            }
            else if (e.KeyCode == Keys.F4)
            {
                btnSettle_Click(sender, e);
            }
            else if (e.KeyCode == Keys.F5)
            {
                btnCancel_Click(sender, e);
            }
            else if (e.KeyCode == Keys.F6)
            {
                btnSale_Click(sender, e);
            }
            else if (e.KeyCode == Keys.F7)
            {
                btnChangepass_Click(sender, e);
            }
            else if(e.KeyCode == Keys.F8)
            {
                txtSearch.SelectionStart =0;
                txtSearch.SelectionLength = txtSearch.Text.Length;
            }
            else if (e.KeyCode == Keys.F10)
            {
                btnClose_Click(sender, e);
            }

        }

        private void btnChangepass_Click(object sender, EventArgs e)
        {
            frmChangePassWord frm = new frmChangePassWord(this);
            frm.ShowDialog();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Cancel all this transaction?","Cancel Transaction",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
            {
                cn.Open();
                cm = new SqlCommand("delete from tbl_Cart where transNo like '"+ lblTransNo.Text +"' and status like 'Pending'",cn);
                cm.ExecuteNonQuery();
                cn.Close();
                MessageBox.Show("Transaction has been successfully all cancelled!","Cancel Transaction",MessageBoxButtons.OK,MessageBoxIcon.Information);
                LoadCart();
                lblTransNo.Text = "0000000000";
                txtSearch.Enabled = false;
                txtSearch.Clear();
            }
        }

        private void panel9_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
