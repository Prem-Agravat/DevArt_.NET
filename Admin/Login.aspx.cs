using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DevArt.Admin
{
    /// <summary>
    /// Staff sign-in, reached from the "Admin Panel" link on the customer login
    /// (Figma frame 1).
    /// </summary>
    public partial class AdminLogin : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void cvCredentials_ServerValidate(object source, ServerValidateEventArgs args)
        {
            string email = txtEmail.Text.Trim();
            string pass = txtPassword.Text;
            string envEmail = DevArt.Models.EnvConfig.Get("ADMIN_EMAIL");
            string envPass  = DevArt.Models.EnvConfig.Get("ADMIN_PASSWORD");

            args.IsValid =
                DevArt.Models.DbHelper.AdminExists(email, pass) ||
                (!string.IsNullOrEmpty(envPass) &&
                 string.Equals(email, envEmail, StringComparison.OrdinalIgnoreCase) &&
                 pass == envPass);
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            Page.Validate("AdminLogin");
            if (!Page.IsValid) return;

            Session[AdminMaster.AdminSessionKey] = txtEmail.Text.Trim();
            Response.Redirect("Dashboard.aspx", false);
        }
    }
}
