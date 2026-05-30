<%@ Page Title="" Language="C#" MasterPageFile="~/MasterF/SMS.master" AutoEventWireup="true" CodeFile="SingleSMS_New.aspx.cs" Inherits="SMS_SingleSMS_New" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

<%--<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>IRIS INTERNATIONAL SCHOOL</title>--%>

    <script src="../../js/jquery-1.10.2.min.js" type="text/javascript"></script>

    <script src="../../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <link href="../../App_Themes/Theme1/jquery.alerts.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />

    <script src="../../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>

    <script src="../../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>

    <style type="text/css">
        .styled-button-11
        {
            background: #FEDA71;
            background: -moz-linear-gradient(top,#FEDA71 0%,#FEBB49 100%);
            background: -webkit-gradient(linear,left top,left bottom,color-stop(0%,#FEDA71),color-stop(100%,#FEBB49));
            background: -webkit-linear-gradient(top,#FEDA71 0%,#FEBB49 100%);
            background: -o-linear-gradient(top,#FEDA71 0%,#FEBB49 100%);
            background: -ms-linear-gradient(top,#FEDA71 0%,#FEBB49 100%);
            background: linear-gradient(top,#FEDA71 0%,#FEBB49 100%);
            filter: progid: DXImageTransform.Microsoft.gradient( startColorstr='#FEDA71',endColorstr='#FEBB49',GradientType=0);
            padding: 8px 18px;
            color: #623F1D;
            font-family: 'Helvetica Neue' ,sans-serif;
            font-size: 16px;
            border-radius: 48px;
            -moz-border-radius: 48px;
            -webkit-border-radius: 48px;
            border: 1px solid #623F1D;
        }
    </style>

    <script type="text/javascript">
        $(document).ready(function (e) {
            $('#<%= txtmessage.ClientID %>').bind("keyup", function () {
                var a;
                //alert("aaa" + $('#<%= txtmessage.ClientID %>')[0].value.length);
                $("#spncnt")[0].innerHTML = $('#<%= txtmessage.ClientID %>')[0].value.length;
            });
        });

        function AnotherFunction(data) {

            //            jAlert('' + data, 'information Message', function(r) {
            //                parent.jQuery.fancybox.close();
            //            });
            // return;


            //fnGetMailPage();
        }
        function fnCloseFunction() {
            parent.jQuery.fancybox.close();
        }
        
    </script>


    <a data-fancybox-type="iframe" id="myfancymail" class="fancybox" style="display: none;"
        href="../SMS/SMS_EMAIL/Single_MAIL.aspx"></a>
    <div align="center">
        <div class="well">
            <table style="width: 51%" class="table table-striped table-bordered bootstrap-datatable datatable responsive dataTable">
                <%-- <tr>
            <td colspan="2" align="center">
                 &nbsp;</td>
        </tr>--%>
                <tr>
                    <td style="width: 400px" align="center">
                        <b><span style="font-size: medium; font-family: Book Antiqua;">&nbsp;Contact Number </span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        </b>
                    </td>
                    <td style="width: 484px">
                        <asp:TextBox ID="txtContactNo" runat="server" Width="342px" Height="80px" TextMode="MultiLine"
                            class="form-control" Style="float: left;"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="RequiredFieldValidator"
                            Style="float: left;" ControlToValidate="txtContactNo" Font-Bold="True" Font-Size="Large">*</asp:RequiredFieldValidator>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    </td>
                </tr>
                <tr>
                    <td style="width: 400px" align="center">
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <b>Message</b>&nbsp;&nbsp;
                    </td>
                    <td style="width: 484px">
                        <asp:TextBox ID="txtmessage" MaxLength="10000" runat="server" Height="139px" Width="346px"
                            TextMode="MultiLine" class="form-control" Style="float: left;"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtmessage"
                            ErrorMessage="*" Font-Bold="True" Font-Size="Large" Style="float: left;"></asp:RequiredFieldValidator>
                      <%--  <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate=""
                            ErrorMessage="*" Font-Bold="True" Font-Size="Large" Style="float: left;" ValidationExpression="^\s*([^\s]\s*){0,160}$"></asp:RegularExpressionValidator>--%>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        Count : <span id="spncnt"></span>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center" style="text-align:center;">
                        <asp:Button ID="btnSubmit" runat="server" Text="SEND" Height="36px" class="btn btn-primary btn-lg"
                            OnClick="btnSubmit_Click" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btnClear" runat="server" Text="Clear" Height="35px" Width="67px"
                            class="btn-danger" OnClick="btnClear_Click" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <%--<asp:Button ID="btnclose" runat="server" Text="Close" Height="35px" Width="67px"
                            class="styled-button-11" OnClientClick="fnCloseFunction();" />--%>
                        <input class="btn-btn-primary btn-lg" id="btnexit" value="Exit" type="button" onclick="window.location='../SMS/Send_SMS.aspx'" />

                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        <asp:Label ID="Label1" runat="server" ForeColor="#0000CC"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
    </div>
 

</asp:Content>

