using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MileageCalculator
{
    public partial class History : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UserId"] == null)
                {
                    Response.Redirect("Login.aspx");
                }
                
                txtFromDate.Text = DateTime.Today.AddMonths(-1).ToString("yyyy-MM-dd");
                txtToDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                
                LoadVehicleFilter();
                LoadTripHistory();
            }
        }
        
        private void LoadVehicleFilter()
        {
            Vehicle vehicle = new Vehicle();
            DataTable dt = vehicle.GetAllVehicles();
            
            ddlVehicleFilter.DataSource = dt;
            ddlVehicleFilter.DataTextField = "Model";
            ddlVehicleFilter.DataValueField = "VehicleId";
            ddlVehicleFilter.DataBind();
            
            ddlVehicleFilter.Items.Insert(0, new ListItem("All Vehicles", "0"));
        }
        
        private void LoadTripHistory()
        {
            int userId = Convert.ToInt32(Session["UserId"]);
            DateTime fromDate = Convert.ToDateTime(txtFromDate.Text);
            DateTime toDate = Convert.ToDateTime(txtToDate.Text);
            int vehicleId = Convert.ToInt32(ddlVehicleFilter.SelectedValue);
            
            Trip trip = new Trip();
            DataTable dt = trip.GetUserTrips(userId);
            
            // Apply filters
            DataView dv = dt.DefaultView;
            dv.RowFilter = "TripDate >= #{fromDate.ToString("MM/dd/yyyy")}# AND TripDate <= #{toDate.ToString("MM/dd/yyyy")}#";
            
            if (vehicleId > 0)
            {
                dv.RowFilter += " AND VehicleId = {vehicleId}";
            }
            
            gvTripHistory.DataSource = dv.ToTable();
            gvTripHistory.DataBind();
            
            // Calculate summary
            decimal totalTrips = 0, totalDistance = 0, totalFuel = 0, totalCost = 0;
            foreach (DataRowView row in dv)
            {
                totalTrips++;
                totalDistance += Convert.ToDecimal(row["Distance"]);
                totalFuel += Convert.ToDecimal(row["FuelUsed"]);
                totalCost += Convert.ToDecimal(row["TotalCost"]);
            }
            
            lblTotalTrips.Text = totalTrips.ToString();
            lblTotalDistance.Text = totalDistance.ToString("F2");
            lblTotalFuel.Text = totalFuel.ToString("F2");
            lblTotalCost.Text = totalCost.ToString("F2");
        }
        
        protected void btnFilter_Click(object sender, EventArgs e)
        {
            LoadTripHistory();
        }
        
        protected void gvTripHistory_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTripHistory.PageIndex = e.NewPageIndex;
            LoadTripHistory();
        }
    }
}