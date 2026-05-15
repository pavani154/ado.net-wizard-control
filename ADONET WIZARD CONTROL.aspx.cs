using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ado.netwizardcontrol
{
    public partial class ADONET_WIZARD_CONTROL : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Unnamed1_Click(object sender, EventArgs e)
        {
            string conncetionstring = "server=PAVANISREE\\SQLEXPRESS database=mydatabase userid= PAVANISREE/shine Trusted_Connection=true";
            SqlConnection conn = new SqlConnectionl(conncetionstring);
            double newsal = double.Parse(txtsal.Text);
            Sqlcommand cmd = new Sqlcommand("update emp set salary=@newsal where empno=@eno", conn);
            cmd.Parameters.AddWithValue("@eno", empno);
            cmd.Parameters.AddWithValue("@newsal", newsal);
            conn.Open();
            int i = cmd.ExecuteNonQuery();
            conn.Close();
            if (i == 1)
            {
                lblmsg.Text = "salary is updted";
            }
            else
            {
                lblmsg.Text = "salary is not  updted";
            }

            txtempno.Text = "";
            txtsal.Text = "";
            txtempno.Focus();
        }
    }

    
}