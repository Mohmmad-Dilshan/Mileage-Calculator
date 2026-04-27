using System;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MileageCalculator
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UserId"] == null)
                {
                    Response.Redirect("Login.aspx");
                }
                
                lblUserName.Text = Session["FullName"].ToString();
                txtTripDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                
                LoadVehicles();
                LoadDashboardStats();
                LoadRecentTrips();
            }
        }
        
        private void LoadVehicles()
        {
            Vehicle vehicle = new Vehicle();
            DataTable dt = vehicle.GetAllVehicles();
            
            ddlVehicle.DataSource = dt;
            ddlVehicle.DataTextField = "Model";
            ddlVehicle.DataValueField = "VehicleId";
            ddlVehicle.DataBind();
            
            ddlVehicle.Items.Insert(0, new ListItem("Select Vehicle", "0"));
        }
        
        private void LoadDashboardStats()
        {
            int userId = Convert.ToInt32(Session["UserId"]);
            Trip trip = new Trip();
            DataTable dt = trip.GetTripSummary(userId);
            
            if (dt.Rows.Count > 0)
            {
                lblTotalTrips.Text = dt.Rows[0]["TotalTrips"].ToString();
                lblTotalDistance.Text = Convert.ToDecimal(dt.Rows[0]["TotalDistance"]).ToString("F2");
                lblAvgMileage.Text = Convert.ToDecimal(dt.Rows[0]["AvgMileage"]).ToString("F2");
                lblTotalCost.Text = Convert.ToDecimal(dt.Rows[0]["TotalCost"]).ToString("F2");
            }
        }
        
        private void LoadRecentTrips()
        {
            int userId = Convert.ToInt32(Session["UserId"]);
            Trip trip = new Trip();
            DataTable dt = trip.GetUserTrips(userId);
            
            // Show only recent 5 trips
            if (dt.Rows.Count > 5)
            {
                DataTable recentDt = dt.Clone();
                for (int i = 0; i < 5; i++)
                {
                    recentDt.ImportRow(dt.Rows[i]);
                }
                gvRecentTrips.DataSource = recentDt;
            }
            else
            {
                gvRecentTrips.DataSource = dt;
            }
            
            gvRecentTrips.DataBind();
        }
        
        protected void ddlVehicle_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlVehicle.SelectedValue != "0")
            {
                int vehicleId = Convert.ToInt32(ddlVehicle.SelectedValue);
                Vehicle vehicle = new Vehicle();
                Vehicle vehicleInfo = vehicle.GetVehicleById(vehicleId);
                
                if (vehicleInfo != null)
                {
                    vehicleInfo.Visible = true;
                    lblSelectedVehicle.Text = vehicleInfo.Model;
                    lblVehicleMileage.Text = vehicleInfo.Mileage.ToString("F2");
                    lblFuelType.Text = vehicleInfo.FuelType;
                }
            }
            else
            {
                vehicleInfo.Visible = false;
            }
        }
        
        protected void btnAddTrip_Click(object sender, EventArgs e)
        {
            if (ddlVehicle.SelectedValue == "0")
            {
                ShowMessage("Please select a vehicle", "error");
                return;
            }
            
            if (string.IsNullOrEmpty(txtDistance.Text) || string.IsNullOrEmpty(txtFuelUsed.Text))
            {
                ShowMessage("Please enter distance and fuel used", "error");
                return;
            }
            
            decimal distance = Convert.ToDecimal(txtDistance.Text);
            decimal fuelUsed = Convert.ToDecimal(txtFuelUsed.Text);
            decimal fuelPrice = string.IsNullOrEmpty(txtFuelPrice.Text) ? 0 : Convert.ToDecimal(txtFuelPrice.Text);
            
            if (fuelUsed == 0)
            {
                ShowMessage("Fuel used cannot be zero", "error");
                return;
            }
            
            decimal calculatedMileage = distance / fuelUsed;
            decimal totalCost = fuelUsed * fuelPrice;
            
            Trip trip = new Trip();
            trip.UserId = Convert.ToInt32(Session["UserId"]);
            trip.VehicleId = Convert.ToInt32(ddlVehicle.SelectedValue);
            trip.Distance = distance;
            trip.FuelUsed = fuelUsed;
            trip.FuelPrice = fuelPrice;
            trip.TripDate = Convert.ToDateTime(txtTripDate.Text);
            trip.Purpose = txtPurpose.Text;
            trip.CalculatedMileage = calculatedMileage;
            trip.TotalCost = totalCost;
            
            if (trip.AddTrip())
            {
                ShowMessage("Trip added successfully!", "success");
                
                // Clear form
                txtDistance.Text = "";
                txtFuelUsed.Text = "";
                txtPurpose.Text = "";
                
                // Refresh data
                LoadDashboardStats();
                LoadRecentTrips();
            }
            else
            {
                ShowMessage("Failed to add trip. Please try again.", "error");
            }
        }
        
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Response.Redirect("Login.aspx");
        }
        
        private void ShowMessage(string message, string type)
        {
            // You can implement a message display system here
            // For simplicity, using a JavaScript alert
            ScriptManager.RegisterStartupScript(this, GetType(), "showMessage", 
                $"alert('{message}');", true);
        }
    }
}