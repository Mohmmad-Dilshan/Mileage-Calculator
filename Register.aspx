<%@ Page Title="Register" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="MileageCalculator.Register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="form-container">
        <h2 class="form-title">Create New Account</h2>
        
        <div class="form-group">
            <label for="txtFullName">Full Name</label>
            <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" placeholder="Enter your full name"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvFullName" runat="server" ControlToValidate="txtFullName" 
                ErrorMessage="Full name is required" Display="Dynamic" CssClass="error-message"></asp:RequiredFieldValidator>
        </div>
        
        <div class="form-group">
            <label for="txtEmail">Email</label>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Enter your email" TextMode="Email"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" 
                ErrorMessage="Email is required" Display="Dynamic" CssClass="error-message"></asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" 
                ErrorMessage="Invalid email format" Display="Dynamic" CssClass="error-message"></asp:RegularExpressionValidator>
        </div>
        
        <div class="form-group">
            <label for="txtPassword">Password</label>
            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" placeholder="Create a password" TextMode="Password"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" 
                ErrorMessage="Password is required" Display="Dynamic" CssClass="error-message"></asp:RequiredFieldValidator>
        </div>
        
        <div class="form-group">
            <label for="txtConfirmPassword">Confirm Password</label>
            <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" placeholder="Confirm your password" TextMode="Password"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvConfirmPassword" runat="server" ControlToValidate="txtConfirmPassword" 
                ErrorMessage="Please confirm password" Display="Dynamic" CssClass="error-message"></asp:RequiredFieldValidator>
            <asp:CompareValidator ID="cvPasswords" runat="server" ControlToValidate="txtConfirmPassword" 
                ControlToCompare="txtPassword" ErrorMessage="Passwords do not match" Display="Dynamic" CssClass="error-message"></asp:CompareValidator>
        </div>
        
        <div class="form-group">
            <label for="ddlVehicleType">Preferred Vehicle Type</label>
            <asp:DropDownList ID="ddlVehicleType" runat="server" CssClass="form-control">
                <asp:ListItem Value="">Select Vehicle Type</asp:ListItem>
                <asp:ListItem Value="Car">Car</asp:ListItem>
                <asp:ListItem Value="Bike">Bike/Scooter</asp:ListItem>
                <asp:ListItem Value="SUV">SUV</asp:ListItem>
                <asp:ListItem Value="Electric">Electric Vehicle</asp:ListItem>
                <asp:ListItem Value="Truck">Truck</asp:ListItem>
                <asp:ListItem Value="Auto">Auto Rickshaw</asp:ListItem>
            </asp:DropDownList>
        </div>
        
        <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn btn-primary" OnClick="btnRegister_Click" />
        
        <div class="form-footer">
            Already have an account? <asp:HyperLink ID="hlLogin" runat="server" NavigateUrl="~/Login.aspx">Login</asp:HyperLink>
        </div>
        
        <asp:Label ID="lblMessage" runat="server" CssClass="message" Visible="false"></asp:Label>
    </div>
</asp:Content>