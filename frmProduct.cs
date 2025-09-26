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
    public partial class frmProduct : Form
    {

        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DB_Connection dbcon = new DB_Connection();
        SqlDataReader dr;
        frmProductList flist;
        public frmProduct(frmProductList frm)
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            flist = frm;
            GetPcode();
            GetBarcode();
        }
        private void GetPcode()
        {
            cn.Open();
            cm = new SqlCommand("SELECT TOP 1 pcode FROM tbl_Product ORDER BY pcode DESC", cn);
            dr = cm.ExecuteReader();
            dr.Read();
            if (dr.HasRows)
            {
                string pcode = dr["pcode"].ToString();
                int number = int.Parse(pcode.Substring(3));
                number++;
                txtPcode.Text = "KPT" + number.ToString("000");
            }
            else
            {
                txtPcode.Text = "KPT001";
            }
            dr.Close();
            cn.Close();
        }
        private void GetBarcode()
        { 
            {
                cn.Open();
                cm = new SqlCommand("SELECT TOP 1 barcode FROM tbl_Product ORDER BY barcode DESC", cn);
                dr = cm.ExecuteReader();
                dr.Read();
                if (dr.HasRows)
                {
                    string barcode = dr["barcode"].ToString();
                    int number = int.Parse(barcode.Substring(3));
                    number++;
                    txtBarcode.Text = "BAR" + number.ToString("000");
                }
                else
                {
                    txtBarcode.Text = "BAR001";
                }
                dr.Close();
                cn.Close();
            }
        }
        public void LoadCategory()
        {
            cboCategory.Items.Clear();
            cn.Open();
            cm = new SqlCommand("Select category from tbl_Category", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                cboCategory.Items.Add(dr[0]).ToString();
            }
            dr.Close();
            cn.Close();
        }
        public void LoadBrand()
        {
            cboBrand.Items.Clear();
            cn.Open();
            cm = new SqlCommand("Select brand from tbl_Brand", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                cboBrand.Items.Add(dr[0]).ToString();
            }
            dr.Close();
            cn.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        public void Clear()
        {
            txtPcode.Clear();
            txtPdesc.Clear();
            txtPrice.Clear();
            txtBarcode.Clear();
            txtReorder.Clear();
            cboBrand.Text = "";
            cboCategory.Text = "";
            txtPcode.Focus();
            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtPdesc.Text == "")
                {
                    MessageBox.Show("Please enter product description");
                    txtPdesc.Focus();
                    return;
                }
                else if (cboBrand.Text == "")
                {
                    MessageBox.Show("Please select brand");
                    cboBrand.Focus();
                    return;
                }
                else if (cboCategory.Text == "")
                {
                    MessageBox.Show("Please select category");
                    cboCategory.Focus();
                    return;
                }
                else if (txtPrice.Text == "")
                {
                    MessageBox.Show("Please enter price");
                    txtPrice.Focus();
                    return;
                }
                else if (txtReorder.Text == "")
                {
                    MessageBox.Show("Please enter reorder level");
                    txtReorder.Focus();
                    return;
                }

                else if (MessageBox.Show("Do you want to save this product?","Save product",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string bid = ""; string cid = "";
                    cn.Open();
                    cm = new SqlCommand("Select id from tbl_Brand where brand like '" + cboBrand.Text + "'", cn);
                    dr = cm.ExecuteReader();
                    dr.Read();
                    if (dr.HasRows) { bid = dr[0].ToString(); }
                    dr.Close();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("Select id from tbl_Category where category like '" + cboCategory.Text + "'", cn);
                    dr = cm.ExecuteReader();
                    dr.Read();
                    if (dr.HasRows) { cid = dr[0].ToString(); }
                    dr.Close();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("INSERT INTO tbl_Product (pcode,barcode,pdesc,bid,cid,price,reorder) Values (@pcode,@barcode,@pdesc,@bid,@cid,@price,@reorder)", cn);
                    cm.Parameters.AddWithValue("@pcode", txtPcode.Text);
                    cm.Parameters.AddWithValue("@barcode", txtBarcode.Text);
                    cm.Parameters.AddWithValue("@pdesc", txtPdesc.Text);
                    cm.Parameters.AddWithValue("@bid", bid);
                    cm.Parameters.AddWithValue("@cid", cid);
                    cm.Parameters.AddWithValue("@price", txtPrice.Text);
                    cm.Parameters.AddWithValue("@reorder",txtReorder.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Product has been saved succesfully");
                    flist.LoadRecords();
                    Clear();
                    this.Dispose();

                }
                
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtPdesc.Text == "")
                {
                    MessageBox.Show("Please enter product description");
                    txtPdesc.Focus();
                    return;
                }
                else if (cboBrand.Text == "")
                {
                    MessageBox.Show("Please select brand");
                    cboBrand.Focus();
                    return;
                }
                else if (cboCategory.Text == "")
                {
                    MessageBox.Show("Please select category");
                    cboCategory.Focus();
                    return;
                }
                else if (txtPrice.Text == "")
                {
                    MessageBox.Show("Please enter price");
                    txtPrice.Focus();
                    return;
                }
                else if (txtReorder.Text == "")
                {
                    MessageBox.Show("Please enter reorder level");
                    txtReorder.Focus();
                    return;
                }

                else if (MessageBox.Show("Do you want to update this product?", "Save product", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string bid = ""; string cid = "";
                    cn.Open();
                    cm = new SqlCommand("Select id from tbl_Brand where brand like '" + cboBrand.Text + "'", cn);
                    dr = cm.ExecuteReader();
                    dr.Read();
                    if (dr.HasRows) { bid = dr[0].ToString(); }
                    dr.Close();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("Select id from tbl_Category where category like '" + cboCategory.Text + "'", cn);
                    dr = cm.ExecuteReader();
                    dr.Read();
                    if (dr.HasRows) { cid = dr[0].ToString(); }
                    dr.Close();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("Update tbl_Product SET pdesc = @pdesc,barcode=@barcode,bid=@bid,cid=@cid,price=@price, reorder=@reorder where pcode like @pcode", cn);
                    cm.Parameters.AddWithValue("@pcode", txtPcode.Text);
                    cm.Parameters.AddWithValue("@barcode", txtBarcode.Text);
                    cm.Parameters.AddWithValue("@pdesc", txtPdesc.Text);
                    cm.Parameters.AddWithValue("@bid", bid);
                    cm.Parameters.AddWithValue("@cid", cid);
                    cm.Parameters.AddWithValue("@price", Double.Parse(txtPrice.Text));
                    cm.Parameters.AddWithValue("@reorder", int.Parse(txtReorder.Text));
                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Product has been updated succesfully");
                    flist.LoadRecords();
                    Clear();
                    this.Dispose();

                }

            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == 46)
            {

            }else if(e.KeyChar == 8)
            {

            }else if( (e.KeyChar < 48) || (e.KeyChar > 57))
            {
                e.Handled = true;
            }

            
        }

        private void frmProduct_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void cboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtPdesc_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtPcode_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtBarcode_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
