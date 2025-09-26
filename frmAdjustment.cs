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
    public partial class frmAdjustment : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DB_Connection dbcon = new DB_Connection();
        SqlDataReader dr;
        int _qty = 0;    
        public frmAdjustment()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            datagridviewSetup.SetDefaultStyles(dataGridView1);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
        public void ReferenceNO()
        {
            Random rnd = new Random();
            txtRef.Text = rnd.Next().ToString();
        }
        public void LoadRecords()
        {
            int i = 0;
            dataGridView1.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("Select p.pcode, p.barcode, p.pdesc, b.brand, c.category, p.price, p.qty from tbl_Product as p inner join tbl_Brand as b on b.id = p.bid inner join tbl_Category as c on c.id = p.cid where p.pdesc like'%" + txtSearch.Text + "%'", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
                dataGridView1.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString());
            }
            dr.Close();
            cn.Close();

        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
           if(e.KeyChar == 13)
            {
                LoadRecords();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dataGridView1.Columns[e.ColumnIndex].Name;
            if(colName == "Select")
            {
               txtpcode.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
               txtdesc.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
                _qty = int.Parse(dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString());
            }
           
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if(int.Parse(txtqty.Text) > _qty)
                {
                    MessageBox.Show("Quantity is not enough!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
               
                if(cbcommand.Text == "REMOVE FROM INVENTORY")
                {
                  sqlStatement("UPDATE tbl_Product SET qty = (qty - " + int.Parse(txtqty.Text) + ") WHERE pcode like '" + txtpcode.Text + "'");
                } 
                else if(cbcommand.Text == "ADD TO INVENTORY")
                {
                   sqlStatement("UPDATE tbl_Product SET qty = (qty + " + int.Parse(txtqty.Text) + ") WHERE pcode like '" + txtpcode.Text + "'");
                }

                sqlStatement("INSERT INTO tbl_Adjustment (referenceno, pcode,  qty, action,remarks, sdate, [user] )VALUES('" + txtRef.Text + "','" + txtpcode.Text + "'," + int.Parse(txtqty.Text) + ",'" + cbcommand.Text + "','" + txtremarks.Text + "','" + DateTime.Now.ToShortDateString() + "','"+txtuser.Text+"')");
                MessageBox.Show("Adjustment has been successfully saved.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRecords();
                Clear();
            } catch (Exception ex)
            {
                cn.Close(); 
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void Clear()
        {
            txtpcode.Clear();
            txtdesc.Clear();
            txtqty.Clear();
            txtRef.Clear();
            cbcommand.Text =""; ;
            txtremarks.Clear();
            ReferenceNO();
        }
        public void sqlStatement(string _sql)
        {
            cn.Open();
            cm = new SqlCommand(_sql, cn);
            cm.ExecuteNonQuery();
            cn.Close();
        }
    }
}
