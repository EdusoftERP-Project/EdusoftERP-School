<%@ Page Language="C#" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="TimeTableEntryPages_New" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>JES ENGLISH SCHOOL</title>
    <link href="Style/NewWindow.css" rel="stylesheet" type="text/css" />

    <script src="../Javascript/json2.js" type="text/javascript"></script>

    <link href="../App_Themes/Theme1/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <link href="../App_Themes/Theme1/jquery.alerts.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>

    <script type="text/javascript" language="javascript">



        function fnonclose(Aru_Retrun) {
            debugger;
            if (window.parent && window.parent.$.fancybox) {
                window.parent.$.fancybox.close();
            } else {
                $('body', top.document).removeClass('fancybox-lock');
                $('.fancybox-overlay', top.document).css('display', 'none');
            }
            
            if (window.parent && typeof window.parent.fnGetExistingDetails === 'function') {
                window.parent.fnGetExistingDetails();
            } else {
                window.parent.location.href = "../CLASS_TT/Timetable?Aru="+Aru_Retrun+"";
            }
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div align="center" class="NewDiv">
        <table class="NewTable" cellpadding="8" cellspacing="8">
            <tr>
                <td>
                    <p class="TextHeading">
                        Subject:</p>
                </td>
                <td>
                    <asp:DropDownList ID="ddlsubject" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlsubject_SelectedIndexChanged"
                        OnDataBound="ddlsubject_DataBound" CssClass="Droupdownclass"  Height="36px" Width="136px">
                    </asp:DropDownList>
                    <input type="text" id="txtsubj" runat="server" class="textbox" style="display: none" />
                </td>
            </tr>
            <tr>
                <td>
                    <p class="TextHeading">
                        Teacher Name:</p>
                </td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlprofessor" runat="server" CssClass="Droupdownclass" 
                                Height="36px" Width="136px">
                            </asp:DropDownList>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="ddlsubject" EventName="SelectedIndexChanged" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
                <td>
                    <input type="text" id="txtprofessorname" runat="server" class="textbox" style="display: none" />
                </td>
            </tr>

            <tr>
                <td>
                </td>
                <td>
                    <asp:LinkButton ID="lnkDelete" runat="server" ForeColor="#996633" OnClick="lnkDelete_Click"  style="display: none">Delete Details</asp:LinkButton>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
                <td>
                    <input class="button" id="btnsubmit" value="Insert" type="button" onclick="insertdetails();"
                        style="display: none" />
                    <asp:Button ID="btnInsert" runat="server" Text="INSERT" OnClick="btnInsert_Click"
                        CssClass="btnSubmit" />
                    <%--   <button id="btnOk" onclick="insertdetails();">
                        OK</button>--%>
                </td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    </asp:UpdatePanel>
                    <input class="button" id="Button1" value="Delete" type="button" onclick="deleteDetails();"
                        style="display: none" />
                </td>
                <%-- <td>
                   <asp:Button ID="Button1" runat="server" Text="Clear" />
                </td>--%>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
