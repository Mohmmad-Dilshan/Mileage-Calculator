using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MileageCalculator
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                User user = new User();
                user.Email = txtEmail.Text.Trim();
                user.Password = txtPassword.Text; // In real application, compare hashed passwords

                if (user.Login())
                {
                    // Store user data in session
                    Session["UserId"] = user.UserId;
                    Session["FullName"] = user.FullName;
                    Session["VehicleType"] = user.VehicleType;

                    // Create authentication ticket
                    FormsAuthentication.RedirectFromLoginPage(user.Email, false);

                    // Redirect to dashboard
                    Response.Redirect("Dashboard.aspx");
                }
                else
                {
                    lblMessage.Text = "Invalid email or password. Please try again.";
                    lblMessage.CssClass = "error-message";
                    lblMessage.Visible = true;
                }
            }
        }
    }
}