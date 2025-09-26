using Microsoft.Reporting.Map.WebForms.BingMaps;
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
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AdminFrm
{
    public partial class frmRecords : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DB_Connection dbcon = new DB_Connection();
        SqlDataAdapter ad = new SqlDataAdapter();
        SqlDataReader dr;
        public frmRecords()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            datagridviewSetup.SetDefaultStyles(dataGridView1);
            datagridviewSetup.SetDefaultStyles(dataGridView2);
            datagridviewSetup.SetDefaultStyles(dataGridView3);
            datagridviewSetup.SetDefaultStyles(dataGridView4);
            datagridviewSetup.SetDefaultStyles(dataGridView5);
            datagridviewSetup.SetDefaultStyles(dataGridView6);
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnLoadRecords_Click_1(object sender, EventArgs e)
        {
            if (cbLoaddata.Text == string.Empty)
            {
                MessageBox.Show("Please select the load data type", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadChartTopSelling();
            LoadRecord();
        }
        private void btnTopPrint_Click(object sender, EventArgs e)
        {
            frmInventoryReport f = new frmInventoryReport();
            if (cbLoaddata.Text == "SORT BY QTY")
            {
                f.LoadTopSelling("select top 10 pcode,pdesc, isnull(sum(qty),0) as qty, isnull(sum(total),0) as total from vwSoldItem where sdate between '"+ dt1.Value.ToString()+"' and '"+dt2.Value.ToString()+"'and status like 'Sold' group by pcode,pdesc order by qty desc", "From:"+dt1.Value.ToString()+"To:"+dt2.Value.ToString(), "TOP SELLING SORT BY QTY");
            }
            else if (cbLoaddata.Text == "SORT BY TOTAL AMOUNT")
            {

                f.LoadTopSelling("select top 10 pcode,pdesc, isnull(sum(qty),0) as qty, isnull(sum(total),0) as total from vwSoldItem where sdate between '"+ dt1.Value.ToString()+"' and '"+dt2.Value.ToString()+"'and status like 'Sold' group by pcode,pdesc order by total desc", "From:"+dt1.Value.ToString()+"To:"+dt2.Value.ToString(), "TOP SELLING SORT BY TOTAL AMOUNT");
            }

            f.ShowDialog();
        }
        public void LoadRecord()
        {
            dataGridView1.Rows.Clear();
            int i = 0;
            cn.Open();
            if(cbLoaddata.Text == "SORT BY QTY")
            {
                cm = new SqlCommand("select top 10 pcode,pdesc, isnull(sum(qty),0) as qty, isnull(sum(total),0) as total from vwSoldItem where sdate between '"+ dt1.Value.ToString()+"' and '"+dt2.Value.ToString()+"'and status like 'Sold' group by pcode,pdesc order by qty desc", cn);
            }
            else if(cbLoaddata.Text == "SORT BY TOTAL AMOUNT")
            {
            cm = new SqlCommand("select top 10 pcode,pdesc, isnull(sum(qty),0) as qty, isnull(sum(total),0) as total from vwSoldItem where sdate between '"+ dt1.Value.ToString()+"' and '"+dt2.Value.ToString()+"'and status like 'Sold' group by pcode,pdesc order by total desc", cn);

            }
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
              dataGridView1.Rows.Add(i,dr["pcode"].ToString(), dr["pdesc"].ToString(), dr["qty"].ToString(), double.Parse(dr["total"].ToString()).ToString("#,##0.00"));
            }
            dr.Close();
            cn.Close();
        }
        private void btnLoadSoldItem_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridView2.Rows.Clear();
                int i = 0;
                cn.Open();
                cm = new SqlCommand("select c.pcode,p.pdesc,c.price,sum(c.qty) as tot_qty, sum(c.disc) as tot_disc ,sum(c.total) as total from tbl_Cart as c inner join tbl_Product as p on c.pcode=p.pcode where status like 'Sold' and sdate between '"+dat1.Value.ToString()+"'and'"+dat2.Value.ToString()+"'group by c.pcode,p.pdesc,c.price", cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    i++;
                    dataGridView2.Rows.Add(i, dr["pcode"].ToString(), dr["pdesc"].ToString(), Double.Parse(dr["price"].ToString()).ToString("#,##0.00"), dr["tot_qty"].ToString(), dr["tot_disc"].ToString(), Double.Parse(dr["total"].ToString()).ToString("#,##0.00"));
                }
                dr.Close();
                cn.Close();

                cn.Open();
                cm = new SqlCommand("select  isnull(sum(total),0) as total from tbl_Cart where status like 'Sold' and sdate between '"+dat1.Value.ToString()+"'and'"+dat2.Value.ToString()+"'", cn);
                lblTotal.Text = Double.Parse(cm.ExecuteScalar().ToString()).ToString("#,##0.00");
                cn.Close();
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnLoadChart_Click(object sender, EventArgs e)
        {
            frmChart f = new frmChart();
            f.lblTitle.Text = "STOCK ADJUSTMENT FROM: " + dat1.Value.ToShortDateString() + " TO " + dat2.Value.ToShortDateString();
            f.LoadChartSold("select p.pdesc,sum(c.total) as total from tbl_Cart as c inner join tbl_Product as p on c.pcode=p.pcode where status like 'Sold' and sdate between '"+dat1.Value.ToString()+"'and'"+dat2.Value.ToString()+"'group by p.pdesc order by total desc");
            f.ShowDialog();

        }
        private void btnPrintSoldItem_Click(object sender, EventArgs e)
        {
            frmInventoryReport f = new frmInventoryReport();
            f.LoadSoldItems("select c.pcode,p.pdesc,c.price,sum(c.qty) as tot_qty, sum(c.disc) as tot_disc ,sum(c.total) as total from tbl_Cart as c inner join tbl_Product as p on c.pcode=p.pcode where status like 'Sold' and sdate between '"+dat1.Value.ToString()+"'and'"+dat2.Value.ToString()+"'group by c.pcode,p.pdesc,c.price", "From:"+dt1.Value.ToString()+"To:"+dt2.Value.ToString());
            f.ShowDialog();

        }

        private void btnPrintInventory_Click(object sender, EventArgs e)
        {
            frmInventoryReport frm = new frmInventoryReport();
            frm.LoadReport();
            frm.ShowDialog();
        }

        private void btnLoadCancelOrder_Click(object sender, EventArgs e)
        {
            CancelledOrders();
        }
        private void btnPrintCancelOrder_Click(object sender, EventArgs e)
        {
            frmInventoryReport f = new frmInventoryReport();
            string param = "Cancelled Orders From: " + dat3.Value.ToShortDateString() + " - " + date4.Value.ToShortDateString();
            f.LoadCancelOrders("select * from vwCancelledOrder where sdate between '" + dat3.Value.ToShortDateString() + "'and '" + date4.Value.ToShortDateString() + "'", param);
            f.ShowDialog();

        }
        private void btnLoadStockHistory_Click(object sender, EventArgs e)
        {
            LoadStockInHistory();
        }

        private void btnPrintLoadStockHistory_Click(object sender, EventArgs e)
        {
            frmInventoryReport f = new frmInventoryReport();
            string param = "Date Covered From: " + dat5.Value.ToShortDateString() + " - " + dat6.Value.ToShortDateString();
            f.LoadStockin("select * from vwStockin where cast(sdate as date) between '" + dat5.Value.ToShortDateString() +"' and '" + dat6.Value.ToShortDateString() + "' and status like 'Done'", param);
            f.ShowDialog();

        }
        public void LoadInventoryList()
        {
            try
            {
                dataGridView4.Rows.Clear();
                cn.Open();
                int i = 0;
                cm = new SqlCommand("select p.pcode, p.barcode, p.pdesc, b.brand, c.category, p.price, p.qty, p.reorder from tbl_Product as p inner join tbl_Brand as b on p.bid=b.id inner join tbl_Category as c on p.cid=c.id",cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    i++;
                    dataGridView4.Rows.Add(i, dr["pcode"].ToString(), dr["barcode"].ToString(), dr["pdesc"].ToString(), dr["brand"].ToString(), dr["category"].ToString(), dr["price"].ToString(), dr["reorder"].ToString(), dr["qty"].ToString());
                }
                dr.Close();
                cn.Close();
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void LoadCriticalItems()
        {
            try
            {
                dataGridView3.Rows.Clear();
                cn.Open();
                int i = 0;
                cm = new SqlCommand("select * from vwCriticalItems",cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    i++;
                    dataGridView3.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString());
                }
                dr.Close();
                cn.Close();
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void CancelledOrders()
        {
            try
            {
                dataGridView5.Rows.Clear();
                cn.Open();
                int i = 0;
                cm = new SqlCommand("select * from vwCancelledOrder where sdate between '"+dat3.Value.ToShortDateString()+"'and '"+date4.Value.ToShortDateString()+"'", cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    i++;
                    dataGridView5.Rows.Add(i, dr["transNo"].ToString(), dr["pcode"].ToString(), dr["pdesc"].ToString(), Double.Parse(dr["price"].ToString()).ToString("#,##0.00"), int.Parse(dr["qty"].ToString()), Double.Parse(dr["total"].ToString()).ToString("#,##0.00"), 
                        dr["sdate"].ToString(), dr["voidby"].ToString(), dr["cancelledby"].ToString(), dr["reason"].ToString(), dr["action"].ToString());
                }
                dr.Close();
                cn.Close();
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void LoadStockInHistory()
        {
            int i = 0;
            dataGridView6.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("select * from vwStockin where cast (sdate as date) between '" + dat5.Value.ToShortDateString() +"' and '" + dat6.Value.ToShortDateString() + "' and status like 'Done'", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
                dataGridView6.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), DateTime.Parse(dr[5].ToString()).ToShortDateString(), dr[6].ToString());
            }
            dr.Close();
            cn.Close();
        }
        public void LoadChartTopSelling()
        {
            cn.Open();
            if (cbLoaddata.Text == "SORT BY QTY")
            {
                 ad = new SqlDataAdapter("select top 10 pdesc, isnull(sum(qty),0) as qty from vwSoldItem where sdate between '"+ dt1.Value.ToString()+"' and '"+dt2.Value.ToString()+"'and status like 'Sold' group by pdesc order by qty desc", cn);
            }
            else if (cbLoaddata.Text == "SORT BY TOTAL AMOUNT")
            {
                ad = new SqlDataAdapter("select top 10 pdesc, isnull(sum(total),0) as total from vwSoldItem where sdate between '"+ dt1.Value.ToString()+"' and '"+dt2.Value.ToString()+"'and status like 'Sold' group by pdesc order by total desc", cn);

            }
            DataSet1 ds = new DataSet1();
            ad.Fill(ds, "TOP SELLING");
            cn.Close();
            chart1.DataSource = ds.Tables["TOP SELLING"];
               
                Series series = chart1.Series[0];
                series.ChartType = SeriesChartType.Doughnut;
                series.Name = "TOP SELLING";
           
                var chart = chart1;
                chart.Series[0].XValueMember = "pdesc";
                if (cbLoaddata.Text == "SORT BY QTY")
                {
                    chart.Series[0].YValueMembers = "qty";
                }
                else if (cbLoaddata.Text == "SORT BY TOTAL AMOUNT")
                {
                    chart.Series[0].YValueMembers = "total";
                }
                chart.Series[0].IsValueShownAsLabel = true;
                if (cbLoaddata.Text == "SORT BY TOTAL AMOUNT")
                {
                    chart.Series[0].LabelFormat = "#,##0.00";
                }
                else if (cbLoaddata.Text == "SORT BY QTY")
                {
                    chart.Series[0].LabelFormat = "#,##0";
                }
            cn.Close();
        }
        private void comboBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
