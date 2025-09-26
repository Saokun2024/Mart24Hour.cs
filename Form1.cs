using System;
using System.Data.SqlClient;
using System.Runtime.Versioning;
using System.Windows.Forms;
using Tulpep.NotificationWindow;

namespace AdminFrm
{
    public partial class Form1 : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DB_Connection dbcon = new DB_Connection();
        SqlDataReader dr;
        public string _pass,_user;
        public Form1()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());          
            MyDashboard();
            NotificationCriticalitems();
            //cn.Open();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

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
            while(dr.Read())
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
        private void btnBrand_Click(object sender, EventArgs e)
        {
            panel3.Controls.Clear();
            frmBrandList frm = new frmBrandList();
            frm.TopLevel = false;
            frm.Visible = true;
            panel3.Controls.Add(frm);
            frm.LoadRecords();
            frm.BringToFront();
            frm.Show();
        }

        private void btnCategory_Click(object sender, EventArgs e)
        {
            panel3.Controls.Clear();
            frmCategoryList frm = new frmCategoryList();
            frm.TopLevel = false;
            frm.Visible = true;
            panel3.Controls.Add(frm);
            frm.LoadCategory();
            frm.BringToFront();
            frm.Show();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            panel3.Controls.Clear();
            frmProductList frm = new frmProductList();
            frm.TopLevel = false;
            frm.Visible = true;
            panel3.Controls.Add(frm);
            frm.BringToFront();
            frm.LoadRecords();
            frm.Show();
        }

        private void btnStockIn_Click(object sender, EventArgs e)
        {
            frmStockIn frm = new frmStockIn();
            frm.LoadStockIn();
            frm.LoadStock();
            frm.ShowDialog();
        }

        private void btnPOS_Click(object sender, EventArgs e)
        {
            //frmPOS frm = new frmPOS();
            //frm.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            panel3.Controls.Clear();
            frmUserAccount frm = new frmUserAccount(this);
            frm.TopLevel = false;
            panel3.Controls.Add(frm);
            frm.txtUser1.Text = _user;
            frm.BringToFront();
            frm.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            frmStoreSetting frm = new frmStoreSetting();
            frm.LoadRecord();
            frm.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            panel3.Controls.Clear();
            frmRecords frm = new frmRecords();
            frm.TopLevel = false;
            frm.LoadCriticalItems();
            frm.LoadInventoryList();
            frm.CancelledOrders();
            frm.LoadStockInHistory();
            panel3.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MyDashboard();
        }

        public void MyDashboard()
        {
            frmDashboard f = new frmDashboard();
            f.TopLevel = false;
            panel3.Controls.Add(f);
            f.lblDailySales.Text = dbcon.DailySales().ToString("#,##0.00");
            f.lblProductLine.Text = dbcon.ProductLine().ToString("#,##0");
            f.lblStockOnHand.Text = dbcon.StockOnHand().ToString("#,##0");
            f.lblCriticalItems.Text = dbcon.CriticalItems().ToString("#,##0");
            f.BringToFront();
            f.Show();
        }
        private void btnSalesHistory_Click(object sender, EventArgs e)
        {
            frmSoldItems frm = new frmSoldItems();
            frm.ShowDialog();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to logout application?","Logout",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)== DialogResult.Yes)
            {
                this.Dispose();
                frmSecurity frm = new frmSecurity();
                frm.Show();
            }
        }

        private void btnVendor_Click(object sender, EventArgs e)
        {
            panel3.Controls.Clear();
            frmVendorList frm = new frmVendorList();
            frm.TopLevel = false;
            panel3.Controls.Add(frm);
            frm.LoadVendor();
            frm.BringToFront();
            frm.Show();
        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmAdjustment f = new frmAdjustment();
            f.LoadRecords();
            f.txtuser.Text = lblRole.Text;
            f.ReferenceNO();
            f.ShowDialog();
        }
    }
}
