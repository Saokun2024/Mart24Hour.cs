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
    public partial class frmChangePassWord : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DB_Connection dbcon = new DB_Connection();
        frmPOS frm;
        SqlDataReader dr;
        public frmChangePassWord(frmPOS f)
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            frm = f;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string _oldPass = dbcon.GetPassWord(frm.lblUser.Text);
                if(_oldPass != txtOld.Text || txtOld.Text == string.Empty)
                {
                    MessageBox.Show("Incorrected old password or empty!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtOld.Focus();
                    return;
                }
                else if(txtNew.Text == string.Empty)
                {
                    MessageBox.Show("Please Input new password!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNew.Focus();
                    return;
                }
                else if(txtNew.Text != txtConfirm.Text)
                {
                    MessageBox.Show("Comfirm new password did not match or empty!","Warning",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtConfirm.Focus();
                    return;
                }
                else if (txtOld.Text == txtNew.Text)
                {
                    MessageBox.Show("New password can not like the old password!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNew.Focus();
                    return;
                }
                else
                {
                    if(MessageBox.Show("Are you sure you want to change your password?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        cn.Open();
                        cm = new SqlCommand("update tbl_User set password=@password where username=@username", cn);
                        cm.Parameters.AddWithValue("@username", frm.lblUser.Text);
                        cm.Parameters.AddWithValue("@password", txtNew.Text);
                        cm.ExecuteNonQuery();
                        cn.Close();
                        MessageBox.Show("Password has been successfully changed!", "Change Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked == true)
            {
                txtOld.PasswordChar = '\0';
                txtNew.PasswordChar = '\0';
                txtConfirm.PasswordChar = '\0';
            }
            else
            {
                txtOld.PasswordChar = '*';
                txtNew.PasswordChar = '*';
                txtConfirm.PasswordChar = '*';
            }
        }
    }
}
