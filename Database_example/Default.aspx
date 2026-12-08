<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="EmployeeTrackApp._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .form-table td { padding: 8px 12px; }
        .btn { padding: 6px 18px; margin-right: 6px; }
    </style>

    <asp:Label ID="Label1" runat="server" Font-Size="X-Large" Font-Bold="True" Text="Employee Management"></asp:Label>
    <br /><br />

    <table class="form-table">
        <tr>
            <td>ID</td>
            <td><asp:TextBox ID="txtId" runat="server"></asp:TextBox></td>
        </tr>
        <tr>
            <td>Name</td>
            <td><asp:TextBox ID="txtName" runat="server"></asp:TextBox></td>
        </tr>
        <tr>
            <td>Department</td>
            <td><asp:TextBox ID="txtDept" runat="server"></asp:TextBox></td>
        </tr>
        <tr>
            <td>Designation</td>
            <td><asp:TextBox ID="txtDesig" runat="server"></asp:TextBox></td>
        </tr>
        <tr>
            <td>Salary</td>
            <td><asp:TextBox ID="txtSalary" runat="server"></asp:TextBox></td>
        </tr>
        <tr>
            <td>Joining Date</td>
            <td><asp:TextBox ID="txtDate" runat="server" TextMode="Date"></asp:TextBox></td>
        </tr>
    </table>

    <br />

    <asp:Button ID="btnInsert" runat="server" Text="Insert" CssClass="btn" OnClick="btnInsert_Click" />
    <asp:Button ID="btnDisplay" runat="server" Text="Display" CssClass="btn" OnClick="btnDisplay_Click" />
    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn" OnClick="btnUpdate_Click" />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn" OnClick="btnDelete_Click" />

    <br /><br />

    Sort by:
    <asp:DropDownList ID="ddlSort" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlSort_SelectedIndexChanged">
        <asp:ListItem Value="EmpId ASC">ID</asp:ListItem>
        <asp:ListItem Value="Name ASC">Name (A-Z)</asp:ListItem>
        <asp:ListItem Value="Salary ASC">Salary (Low to High)</asp:ListItem>
        <asp:ListItem Value="Salary DESC">Salary (High to Low)</asp:ListItem>
        <asp:ListItem Value="JoiningDate ASC">Joining Date (Oldest first)</asp:ListItem>
        <asp:ListItem Value="JoiningDate DESC">Joining Date (Newest first)</asp:ListItem>
    </asp:DropDownList>

    <br /><br />

    <asp:Label ID="lblMsg" runat="server" ForeColor="#0066CC" Font-Bold="True"></asp:Label>

    <br /><br />

    <asp:GridView ID="gvEmp" runat="server" AllowPaging="True" PageSize="5"
        OnPageIndexChanging="gvEmp_PageIndexChanging"
        CellPadding="8" GridLines="Horizontal" Width="733px">
        <HeaderStyle BackColor="#2E5C8A" ForeColor="White" Font-Bold="True" />
        <AlternatingRowStyle BackColor="#F2F6FA" />
        <PagerStyle HorizontalAlign="Center" />
    </asp:GridView>

</asp:Content>