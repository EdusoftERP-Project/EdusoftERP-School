<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EntryCancellation.aspx.cs"
    Inherits="TimeTableEntryPages_New" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>JES ENGLISH SCHOOL</title>
    <link href="Style/NewWindow.css" rel="stylesheet" type="text/css" />

    <%--<script src="../Javascript/json2.js" type="text/javascript"></script>--%>

    <link href="../App_Themes/Theme1/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

   <%-- <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>--%>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <link href="../App_Themes/Theme1/jquery.alerts.css" rel="stylesheet" type="text/css" />

    <%--<script type="text/javascript" src="../Javascript/dateInputmask.js"></script>--%>

    <script type="text/javascript" language="javascript">
        $(document).ready(function() {
            $("#rbtreplace").attr("checked", "checked");
        });


        function fnonclose() {
            $('body', top.document).removeClass('fancybox-lock');
            $('.fancybox-overlay', top.document).css('display', 'none');
            window.parent.location = "../Entry/TimeTableEntry.aspx";
        }
        function fnRadioChnage(control) {
            if (control.id == "rbtcancel") {
                $("#table1").hide();
            }
            if (control.id == "rbtreplace") {
                $("#table1").show();
            }
        }
    </script>

    <style type="text/css">
        .style1
        {
            height: 45px;
        }
        .style2
        {
            height: 27px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div align="center" class="NewDiv">
        <div style="width: 359px; display: none;">
            <input id="rbtreplace" type="radio" name="radio1" value="1" onclick="fnRadioChnage(this)" />Re-Schedule
            <input id="rbtcancel" type="radio" name="radio1" value="2" onclick="fnRadioChnage(this)" />Cancel
        </div>
        <table class="NewTable" cellpadding="8" cellspacing="8" id="table1">
            <tr>
                <td>
                    <p class="TextHeading">
                        Subject:</p>
                </td>
                <td>
                    <asp:DropDownList ID="ddlsubject" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlsubject_SelectedIndexChanged"
                        OnDataBound="ddlsubject_DataBound" CssClass="Droupdownclass">
                    </asp:DropDownList>
                    <input type="text" id="txtsubj" runat="server" class="textbox" style="display: none" />
                </td>
            </tr>
            <tr>
                <td>
                    <p class="TextHeading">
                        Professor Name:</p>
                </td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlprofessor" runat="server" CssClass="Droupdownclass">
                            </asp:DropDownList>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="ddlsubject" EventName="SelectedIndexChanged" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
                <td>
                    <%--<asp:DropDownList ID="ddlprofessor" runat="server" CssClass="Droupdownclass">
                    
                    </asp:DropDownList>--%>
                    <input type="text" id="txtprofessorname" runat="server" class="textbox" style="display: none" />
                </td>
            </tr>
            <tr>
                <td class="style2">
                </td>
                <td class="style2">
                    <asp:LinkButton ID="lnkDelete" runat="server" ForeColor="#996633" OnClick="lnkDelete_Click">Reset Details</asp:LinkButton>
                </td>
            </tr>
            <tr style="display: none;">
                <td class="style2">
                    &nbsp;
                </td>
                <td class="style2">
                    <asp:LinkButton ID="lnkDelete0" runat="server" ForeColor="#996633" OnClick="lnkCancelled_Click">Cancel Lecture</asp:LinkButton>
                </td>
            </tr>
        </table>
        <table>
            <tr>
                <td class="style1">
                    &nbsp;
                </td>
                <td class="style1">
                    <input class="button" id="btnsubmit" value="Insert" type="button" onclick="insertdetails();"
                        style="display: none" />
                    <asp:Button ID="btnInsert" runat="server" Text="INSERT" OnClick="btnInsert_Click"
                        CssClass="btnSubmit" Height="33px" />
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
