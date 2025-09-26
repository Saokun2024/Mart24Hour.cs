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
    public partial class frmStockIn : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DB_Connection dbcon = new DB_Connection();
        SqlDataReader dr;
        string stitle = " Product List";
       
        public frmStockIn()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            LoadVendor();
            datagridviewSetup.SetDefaultStyles(dataGridView1);
            datagridviewSetup.SetDefaultStyles(dataGridView2);
        }

        public void LoadStockIn()
        {
            int i = 0;
            dataGridView1.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("select pcode,pdesc,qty ,price from tbl_Product where pdesc like '%" + txtSearch.Text + "%' order by pdesc", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
                dataGridView1.Rows.Add(i,dr[0].ToString(), dr[1].ToString(), dr[2].ToString());
            }
            dr.Close();
            cn.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

         private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            string colName = dataGridView1.Columns[e.ColumnIndex].Name;
            if (colName == "colSelect")
            {
                if(txtRefNo.Text == string.Empty) {MessageBox.Show("Please enter refer no",stitle,MessageBoxButtons.OK,MessageBoxIcon.Warning);txtRefNo.Focus(); return; }
                if (txtBy.Text == string.Empty) { MessageBox.Show("Please enter by no", stitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);txtBy.Focus(); return; }

                if (MessageBox.Show("Add this item?", stitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cn.Open();
                    cm = new SqlCommand("insert into tbl_Stockin (refno,pcode,sdate,stockinby)values(@refno,@pcode,@sdate,@stockinby) ", cn);
                    cm.Parameters.AddWithValue("@refno", txtRefNo.Text);
                    cm.Parameters.AddWithValue("@pcode", dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString());
                    cm.Parameters.AddWithValue("@sdate", dt1.Value);
                    cm.Parameters.AddWithValue("@stockinby", txtBy.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Succesfully added!", stitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadStock();
                }
            }
        }

        public void LoadStock()
        {
            int i = 0;
            dataGridView1.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("select * from vwStockin where refno like '"+ txtRefNo.Text +"' and status like'pending'", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
                dataGridView1.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr["vendor"].ToString());
            }
            dr.Close();
            cn.Close();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dataGridView1.Columns[e.ColumnIndex].Name;
            if (colName == "colDelete")
            {
                if (MessageBox.Show("Do you want to remove this item?", stitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cn.Open();
                    cm = new SqlCommand("delete from tbl_Stockin where id = '" + dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString() + "'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Item has been removed succesfully", stitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadStock();
                }
              
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmSearchProductStockIn frm = new frmSearchProductStockIn(this);
            frm.LoadStockIn();
            frm.ShowDialog();
        }

        private void txtSearch_Click(object sender, EventArgs e)
        {

        }
        public void Clear()
        {
            txtBy.Clear();
            txtRefNo.Clear();
            dt1.Value = DateTime.Now;
        }

        private void LoadStockInHistory()
        {
            int i = 0;
            dataGridView2.Rows.Clear();
            cn.Open(); 
            cm = new SqlCommand("select * from vwStockin where cast (sdate as date) between '" + date1.Value.ToShortDateString() +"' and '" + date2.Value.ToShortDateString() + "' and status like 'Done'", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
                dataGridView2.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), DateTime.Parse(dr[5].ToString()).ToShortDateString(), dr[6].ToString(), dr["vendor"]);
            }
            dr.Close();
            cn.Close();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.Rows.Count > 0)
                {
                    if (MessageBox.Show("Are you sure that you want to save this record?",stitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        
                        for (int i = 0; i < dataGridView1.Rows.Count; i++)
                        {
                            cn.Open();
                            cm = new SqlCommand("update tbl_Product set qty = qty + " + int.Parse(dataGridView1.Rows[i].Cells[5].Value.ToString()) + " where pcode like '" + dataGridView1.Rows[i].Cells[3].Value.ToString() + "'", cn);
                            cm.ExecuteNonQuery();
                            cn.Close();
                          
                            cn.Open();
                            cm = new SqlCommand("update tbl_Stockin set qty = qty + " + int.Parse(dataGridView1.Rows[i].Cells[5].Value.ToString()) + ", status = 'Done' where id like '" + dataGridView1.Rows[i].Cells[1].Value.ToString() + "'", cn);
                            cm.ExecuteNonQuery();
                            cn.Close();
                        }
                        Clear();
                        LoadStock();
                    }
                }
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message, stitle, MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            LoadStockInHistory();
        }

        private void dataGridView2_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            
        }
        public void LoadVendor()
        {
            cbVendor.Items.Clear();
            cn.Open();
            cm = new SqlCommand("select * from tbl_Vendor order by vendor", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                cbVendor.Items.Add(dr["vendor"].ToString());
            }
            dr.Close();
            cn.Close();
        }
        private void cbVendor_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void cbVendor_TextChanged(object sender, EventArgs e)
        {
            cn.Open();
            cm = new SqlCommand("select * from tbl_Vendor where vendor like '" + cbVendor.Text + "'", cn);
            dr = cm.ExecuteReader();
            if (dr.Read())
            {
                lblID.Text = dr["id"].ToString();
                txtContactPerson.Text = dr["contactperson"].ToString();
                txtAddress.Text = dr["address"].ToString();
            }
            dr.Close();
            cn.Close();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Random rnd = new Random();
            txtRefNo.Clear();
            //int i = 0;
            //for(i=0; i < 10; i++)
            //{
               txtRefNo.Text += rnd.Next().ToString();
            //}

        }
    }
}
