using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MileageCalculator
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                User user = new User();
                user.FullName = txtFullName.Text.Trim();
                user.Email = txtEmail.Text.Trim();
                user.Password = txtPassword.Text; // In real application, hash the password
                user.VehicleType = ddlVehicleType.SelectedValue;

                if (user.EmailExists())
                {
                    lblMessage.Text = "Email already exists. Please use a different email.";
                    lblMessage.CssClass = "error-message";
                    lblMessage.Visible = true;
                    return;
                }

                if (user.Register())
                {
                    lblMessage.Text = "Registration successful! You can now login.";
                    lblMessage.CssClass = "success-message";
                    lblMessage.Visible = true;

                    // Clear form
                    txtFullName.Text = "";
                    txtEmail.Text = "";
                    txtPassword.Text = "";
                    txtConfirmPassword.Text = "";
                    ddlVehicleType.SelectedIndex = 0;
                }
                else
                {
                    lblMessage.Text = "Registration failed. Please try again.";
                    lblMessage.CssClass = "error-message";
                    lblMessage.Visible = true;
                }
            }
        }
    }
}