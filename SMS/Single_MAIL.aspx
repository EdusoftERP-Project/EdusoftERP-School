<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Single_MAIL.aspx.cs" Inherits="SMS_SMS_EMAIL_Singel_MAIL" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Untitled Page</title>
    <style type="text/css">
        .btn-lg
        {
            width: 64px;
            height: 33px;
        }
    </style>

    <script src="../../js/jquery-1.10.2.min.js" type="text/javascript"></script>

    <script type="text/javascript" language="javascript">
        function btnClear_Click() {
            $('#<%= txtmessage.ClientID %>')[0].value = "";


        }
    
        
    </script>

</head>
<body>
    <form id="form1" runat="server">
    <div align="center">
        <div class="well">
            <table style="width: 83%" class="table table-striped table-bordered bootstrap-datatable datatable responsive dataTable">
                <tr>
                    <td style="width: 272px" align="center">
                        <b><span style="font-size: medium; text-align: right">Email </span>&nbsp;&nbsp;&nbsp;
                        </b>
                    </td>
                    <td style="width: 484px">
                        <asp:TextBox ID="txtemail" runat="server" Width="380px" Height="89px" TextMode="MultiLine"
                            class="form-control" Style="float: left;" ReadOnly="True"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="RequiredFieldValidator"
                            Style="float: left;" ControlToValidate="txtemail" Font-Bold="True" Font-Size="Large">*</asp:RequiredFieldValidator>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    </td>
                </tr>
                <tr>
                    <td style="width: 272px" align="center">
                        <b><span style="font-size: medium; text-align: center">&nbsp;&nbsp;&nbsp; Subject</span></b>
                    </td>
                    <td style="width: 484px">
                        <asp:TextBox ID="txtSubject" runat="server" Width="371px" Height="37px" class="form-control"
                            Style="float: left;"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtSubject"
                            Style="float: left;" ErrorMessage="*" Font-Bold="True" Font-Size="Large"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td style="width: 272px" align="center">
                        <span style="font-size: medium; text-align: center">&nbsp;&nbsp;&nbsp; <b>Body</b>&nbsp;&nbsp;</span>
                    </td>
                    <td style="width: 484px">
                        <asp:TextBox ID="txtmessage" MaxLength="160" runat="server" Height="125px" Width="418px"
                            TextMode="MultiLine" class="form-control" Style="float: left;"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtmessage"
                            ErrorMessage="*" Font-Bold="True" Font-Size="Large" Style="float: left;"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        &nbsp;&nbsp;&nbsp
                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" Height="36px" class="btn btn-primary btn-lg"
                            OnClick="btnSubmit_Click" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <input class="btn btn-primary btn-lg" value="Clear" type="button" onclick="btnClear_Click();" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Label ID="Label1" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    </form>
</body>
</html>
