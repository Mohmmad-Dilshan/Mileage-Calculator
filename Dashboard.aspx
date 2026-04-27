<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="MileageCalculator.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="dashboard-header">
        <h2>Welcome, <asp:Label ID="lblUserName" runat="server"></asp:Label>!</h2>
        <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="btn-logout" OnClick="btnLogout_Click" />
    </div>
    
    <div class="stats-cards">
        <div class="stat-card">
            <i class="fas fa-road"></i>
            <h3><asp:Label ID="lblTotalDistance" runat="server" Text="0"></asp:Label> km</h3>
            <p>Total Distance</p>
        </div>
        <div class="stat-card">
            <i class="fas fa-gas-pump"></i>
            <h3><asp:Label ID="lblAvgMileage" runat="server" Text="0"></asp:Label> km/L</h3>
            <p>Average Mileage</p>
        </div>
        <div class="stat-card">
            <i class="fas fa-calendar-alt"></i>
            <h3><asp:Label ID="lblTotalTrips" runat="server" Text="0"></asp:Label></h3>
            <p>Total Trips</p>
        </div>
        <div class="stat-card">
            <i class="fas fa-money-bill-wave"></i>
            <h3>₹<asp:Label ID="lblTotalCost" runat="server" Text="0"></asp:Label></h3>
            <p>Total Cost</p>
        </div>
    </div>
    
    <div class="add-trip-form">
        <h3>Add New Trip</h3>
        
        <div class="form-row">
            <div class="form-group">
                <label for="ddlVehicle">Select Vehicle</label>
                <asp:DropDownList ID="ddlVehicle" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlVehicle_SelectedIndexChanged"></asp:DropDownList>
            </div>
            <div class="form-group">
                <label for="txtTripDate">Date</label>
                <asp:TextBox ID="txtTripDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
            </div>
        </div>
        
        <div class="form-row">
            <div class="form-group">
                <label for="txtDistance">Distance (km)</label>
                <asp:TextBox ID="txtDistance" runat="server" CssClass="form-control" placeholder="Enter distance"></asp:TextBox>
            </div>
            <div class="form-group">
                <label for="txtFuelUsed">Fuel Used (L)</label>
                <asp:TextBox ID="txtFuelUsed" runat="server" CssClass="form-control" placeholder="Enter fuel used"></asp:TextBox>
            </div>
        </div>
        
        <div class="form-row">
            <div class="form-group">
                <label for="txtFuelPrice">Fuel Price (per L)</label>
                <asp:TextBox ID="txtFuelPrice" runat="server" CssClass="form-control" placeholder="Enter fuel price" Text="105"></asp:TextBox>
            </div>
            <div class="form-group">
                <label for="txtPurpose">Purpose</label>
                <asp:TextBox ID="txtPurpose" runat="server" CssClass="form-control" placeholder="Trip purpose"></asp:TextBox>
            </div>
        </div>
        
        <div class="vehicle-info" id="vehicleInfo" runat="server" visible="false">
            <p>Selected Vehicle: <strong><asp:Label ID="lblSelectedVehicle" runat="server"></asp:Label></strong></p>
            <p>Mileage: <strong><asp:Label ID="lblVehicleMileage" runat="server"></asp:Label> km/L</strong></p>
            <p>Fuel Type: <strong><asp:Label ID="lblFuelType" runat="server"></asp:Label></strong></p>
        </div>
        
        <asp:Button ID="btnAddTrip" runat="server" Text="Add Trip" CssClass="btn btn-primary" OnClick="btnAddTrip_Click" />
    </div>
    
    <div class="recent-trips">
        <h3>Recent Trips</h3>
        <asp:GridView ID="gvRecentTrips" runat="server" CssClass="trip-table" AutoGenerateColumns="false" EmptyDataText="No trips recorded yet">
            <Columns>
                <asp:BoundField DataField="TripDate" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
                <asp:BoundField DataField="Model" HeaderText="Vehicle" />
                <asp:BoundField DataField="Distance" HeaderText="Distance (km)" DataFormatString="{0:F2}" />
                <asp:BoundField DataField="FuelUsed" HeaderText="Fuel (L)" DataFormatString="{0:F2}" />
                <asp:BoundField DataField="CalculatedMileage" HeaderText="Mileage (km/L)" DataFormatString="{0:F2}" />
                <asp:BoundField DataField="TotalCost" HeaderText="Cost (₹)" DataFormatString="{0:F2}" />
                <asp:BoundField DataField="Purpose" HeaderText="Purpose" />
            </Columns>
        </asp:GridView>
        
        <asp:Button ID="btnViewHistory" runat="server" Text="View Full History" CssClass="btn btn-secondary" PostBackUrl="~/History.aspx" />
    </div>
</asp:Content>