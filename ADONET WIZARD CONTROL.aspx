<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ADONET WIZARD CONTROL.aspx.cs" Inherits="ado.netwizardcontrol.ADONET_WIZARD_CONTROL" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            enter empno <asp:TextBox ID="txtempno" runat="server" Text="empno"></asp:TextBox><br />
            enter new salary <asp:TextBox ID="txtsal" runat="server" Text="newsal"></asp:TextBox><br />
       <asp:Button runat="server" Text="update" OnClick="Unnamed1_Click"  />
            <asp:Label ID="lblmsg" runat="server"></asp:Label>

            </div>
    </form>
</body>
    </html>

