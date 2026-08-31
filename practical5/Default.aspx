<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="AcademicLeaveSystem.Default" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Academic Calendar & Leave Management</title>
    <style>
        body { font-family: Arial; margin: 20px; }
        .box { border: 2px solid #333; padding: 15px; margin-bottom: 20px; border-radius: 8px; }
        h2 { color: #0066cc; }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <!-- Academic Calendar Box -->
        <div class="box">
            <h2>📅 Academic Calendar</h2>
            <asp:Calendar ID="Calendar1" runat="server" OnDayRender="Calendar1_DayRender"></asp:Calendar>
        </div>

        <!-- Leave Application Box -->
        <div class="box">
            <h2>📝 Apply for Leave</h2>
            <asp:TextBox ID="txtReason" runat="server" Placeholder="Reason"></asp:TextBox><br /><br />
            <asp:TextBox ID="txtFromDate" runat="server" Placeholder="From Date (yyyy-mm-dd)"></asp:TextBox><br /><br />
            <asp:TextBox ID="txtToDate" runat="server" Placeholder="To Date (yyyy-mm-dd)"></asp:TextBox><br /><br />
            <asp:Button ID="btnApply" runat="server" Text="Apply Leave" OnClick="btnApply_Click" />
        </div>

        <!-- Leave History Box -->
        <div class="box">
            <h2>📋 Leave History</h2>
            <asp:GridView ID="gvLeaves" runat="server" AutoGenerateColumns="true"></asp:GridView>
        </div>

    </form>
</body>
</html>
