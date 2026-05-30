<%@ Page Language="C#" AutoEventWireup="true" CodeFile="New1.aspx.cs" Inherits="TimeTableEntryPages_New1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>JES ENGLISH SCHOOL</title>
    <style type="text/css">
        .style1
        {
            width: 100%;
        }
        .style2
        {
            width: 260px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <table cellpadding="10" cellspacing="10" class="style1">
            <tr>
                <td class="style2">
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="style2">
                    Subject:
                </td>
                <td>
                    <asp:DropDownList ID="ddlsubject" runat="server" AutoPostBack="True" 
                        onselectedindexchanged="ddlsubject_SelectedIndexChanged">
                    </asp:DropDownList>
                    </td>
            </tr>
            <tr>
                <td class="style2">
                    Professor Name:
                </td>
                <td>
                    <asp:DropDownList ID="ddlprofessor" runat="server" 
                        ondatabound="ddlprofessor_DataBound">
                    </asp:DropDownList>
                    </td>
            </tr>
            <tr>
                <td class="style2">
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="style2">
                    &nbsp;</td>
                <td>
                    <asp:Button ID="Button1" runat="server" Text="Insert" />
                </td>
            </tr>
        </table>
    
    </div>
    </form>
</body>
</html>
