<%@ Page Title="Trip History" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="History.aspx.cs" Inherits="MileageCalculator.History" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="history-header">
        <h2>Trip History</h2>
        <asp:Button ID="btnBack" runat="server" Text="Back to Dashboard" CssClass="btn btn-secondary" PostBackUrl="~/Dashboard.aspx" />
    </div>
    
    <div class="filters">
        <div class="form-row">
            <div class="form-group">
                <label for="txtFromDate">From Date</label>
                <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
            </div>
            <div class="form-group">
                <label for="txtToDate">To Date</label>
                <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
            </div>
            <div class="form-group">
                <label for="ddlVehicleFilter">Vehicle</label>
                <asp:DropDownList ID="ddlVehicleFilter" runat="server" CssClass="form-control">
                    <asp:ListItem Value="0">All Vehicles</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="form-group">
                <label>&nbsp;</label>
                <asp:Button ID="btnFilter" runat="server" Text="Apply Filters" CssClass="btn btn-primary" OnClick="btnFilter_Click" />
            </div>
        </div>
    </div>
    
    <div class="history-content">
        <asp:GridView ID="gvTripHistory" runat="server" CssClass="history-table" AutoGenerateColumns="false" 
            AllowPaging="true" PageSize="10" OnPageIndexChanging="gvTripHistory_PageIndexChanging">
            <Columns>
                <asp:BoundField DataField="TripDate" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
                <asp:BoundField DataField="Model" HeaderText="Vehicle" />
                <asp:BoundField DataField="VehicleType" HeaderText="Type" />
                <asp:BoundField DataField="Distance" HeaderText="Distance (km)" DataFormatString="{0:F2}" />
                <asp:BoundField DataField="FuelUsed" HeaderText="Fuel (L)" DataFormatString="{0:F2}" />
                <asp:BoundField DataField="CalculatedMileage" HeaderText="Mileage (km/L)" DataFormatString="{0:F2}" />
                <asp:BoundField DataField="FuelPrice" HeaderText="Fuel Price (₹)" DataFormatString="{0:F2}" />
                <asp:BoundField DataField="TotalCost" HeaderText="Total Cost (₹)" DataFormatString="{0:F2}" />
                <asp:BoundField DataField="Purpose" HeaderText="Purpose" />
            </Columns>
            <PagerStyle CssClass="grid-pager" />
        </asp:GridView>
        
        <div class="history-summary">
            <h3>Trip Summary</h3>
            <div class="summary-cards">
                <div class="summary-card">
                    <span class="summary-label">Total Trips:</span>
                    <span class="summary-value"><asp:Label ID="lblTotalTrips" runat="server" Text="0"></asp:Label></span>
                </div>
                <div class="summary-card">
                    <span class="summary-label">Total Distance:</span>
                    <span class="summary-value"><asp:Label ID="lblTotalDistance" runat="server" Text="0"></asp:Label> km</span>
                </div>
                <div class="summary-card">
                    <span class="summary-label">Total Fuel:</span>
                    <span class="summary-value"><asp:Label ID="lblTotalFuel" runat="server" Text="0"></asp:Label> L</span>
                </div>
                <div class="summary-card">
                    <span class="summary-label">Total Cost:</span>
                    <span class="summary-value">₹<asp:Label ID="lblTotalCost" runat="server" Text="0"></asp:Label></span>
                </div>
            </div>
        </div>
    </div>
</asp:Content>