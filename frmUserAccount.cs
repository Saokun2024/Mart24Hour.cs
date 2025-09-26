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
    public partial class frmUserAccount : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DB_Connection dbcon = new DB_Connection();
        SqlDataReader dr;
        Form1 f;
        public frmUserAccount(Form1 f)
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            this.f = f;
        }

     

        private void frmUserAccount_Resize(object sender, EventArgs e)
        {
            metroTabControl1.Left = (this.Width - metroTabControl1.Width) / 2;
            metroTabControl1.Top = (this.Width - metroTabControl1.Width) / 2;
        }
        private void Clear()
        {
            txtName.Clear();
            txtPass.Clear();
            txtRetype.Clear();
            cbRole.Text = "";
            txtUser.Clear();
            txtUser.Focus();
            
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtUser.Text) || string.IsNullOrEmpty(txtPass.Text) || string.IsNullOrEmpty(txtRetype.Text)
                    || string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(cbRole.Text))
                {
                    MessageBox.Show("Please input all fills!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                else if (txtPass.Text != txtRetype.Text)
                {
                    MessageBox.Show("Re-Password did not match!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtRetype.Focus();
                    return;
                }
                else
                {
                    cn.Open();
                    cm = new SqlCommand("insert into tbl_User(username,password,role,name)values(@username,@password,@role,@name)", cn);
                    cm.Parameters.AddWithValue("@username", txtUser.Text);
                    cm.Parameters.AddWithValue("@password", txtPass.Text);
                    cm.Parameters.AddWithValue("@role", cbRole.Text);
                    cm.Parameters.AddWithValue("@name", txtName.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("New User Account Has Been Saved!");
                    Clear();
                }
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSave1_Click(object sender, EventArgs e)
        {
            try
            { 
                if (string.IsNullOrEmpty(txtUser1.Text))
                {
                    MessageBox.Show("Please Input Username!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtUser1.Focus();
                    return;
                }
                else if (string.IsNullOrEmpty(txtOldpass1.Text))
                {
                    MessageBox.Show("Please Input Old Password!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtOldpass1.Focus();
                    return;
                }
               
                if (string.IsNullOrEmpty(txtNewpass1.Text))
                {
                    MessageBox.Show("Please Input New Password!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtNewpass1.Focus();
                    return;
                }
                else if (string.IsNullOrEmpty(txtReType1.Text))
                {
                    MessageBox.Show("Please Input Re-Password!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtReType1.Focus();
                    return;
                }
                else if (txtOldpass1.Text != f._pass)
                {
                    MessageBox.Show("Old Password did not match!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtOldpass1.Focus();
                    return;
                }
                else if (txtNewpass1.Text != txtReType1.Text)
                {
                    MessageBox.Show("Re-Password did not match!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtReType1.Focus();
                    return;
                }
                else if (txtNewpass1.Text == txtOldpass1.Text)
                {
                    MessageBox.Show("New Password can not the same old password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtNewpass1.Focus();
                    Clear1();
                    return;
                }
                cn.Open();
                cm = new SqlCommand("update tbl_User set password=@password where username=@username", cn);            
                cm.Parameters.AddWithValue("@password", txtNewpass1.Text); 
                cm.Parameters.AddWithValue("@username", f._user);
                cm.ExecuteNonQuery();
                cn.Close();
                MessageBox.Show("Password has been successfully changed!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNewpass1.Clear();
                txtOldpass1.Clear();
                txtReType1.Clear();
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void txtUser2_TextChanged_1(object sender, EventArgs e)
        {
            try
            {
                cn.Open();
                cm = new SqlCommand("select * from tbl_User where username=@username", cn);
                cm.Parameters.AddWithValue("@username", txtUser2.Text);
                dr = cm.ExecuteReader();
                dr.Read();
                if (dr.HasRows)
                {
                    checkBox1.Checked = bool.Parse(dr["isActive"].ToString());
                }
                else
                {
                   checkBox1.Checked = false;
                }
                dr.Close();
                cn.Close();

            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void btnSave2_Click(object sender, EventArgs e)
        {
            try
            {

                bool found = false;

                cn.Open();
                cm = new SqlCommand("select * from tbl_User where username=@username", cn);
                cm.Parameters.AddWithValue("@username", txtUser2.Text);
                dr = cm.ExecuteReader();
                dr.Read();
                if (dr.HasRows) { found = true; } else { found = false; }
                dr.Close();
                cn.Close();

                if (found == true)
                {
                    cn.Open();
                    cm = new SqlCommand("update tbl_User set isActive=@isActive where username=@username", cn);
                    cm.Parameters.AddWithValue("@isActive", checkBox1.Checked.ToString());
                    cm.Parameters.AddWithValue("@username", txtUser2.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("User Account has been successfully updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtUser2.Clear();
                    checkBox1.Checked = false;
                }
                else 
                {
                    cn.Close();
                    MessageBox.Show("Username not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
        
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnCancel1_Click(object sender, EventArgs e)
        {
            Clear1();
        }
        private void Clear1()
        {
            txtOldpass1.Clear();
            txtNewpass1.Clear();
            txtReType1.Clear();     
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                txtPass.PasswordChar = '\0';
                txtRetype.PasswordChar = '\0';
            }
            else
            {
                txtPass.PasswordChar = '*';
                txtRetype.PasswordChar = '*';
            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked)
            {
                txtOldpass1.PasswordChar = '\0';
                txtNewpass1.PasswordChar = '\0';
                txtReType1.PasswordChar = '\0';
            }
            else
            {
                txtOldpass1.PasswordChar = '*';
                txtNewpass1.PasswordChar = '*';
                txtReType1.PasswordChar = '*';
            }
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
