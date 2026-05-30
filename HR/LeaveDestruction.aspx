<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="LeaveDestruction.aspx.cs" Inherits="HR_LeaveDestruction" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<%--======================================================================JavaScript================================================================================--%>
<script type="text/javascript">
    function DestroyLeave() {
        jConfirm("This action will reset all the available balance leave to ZERO ,keeping EL & granted leave Same", "Warning Message", function (r) {
            if (r == true) {
                jConfirm("Proceed With Action ?", "Warning Message", function (r) {
                    if (r == true)
                    { ResetLeave(); }
                });
            }
        });
    }

    function ResetLeave() {
        $.ajax({
            type: "POST",
            data: "{}",
            url: "LeaveDestruction.aspx/ResetLeave",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d == "100") {
                    jAlert("All Leaves has been reset to ZERO", "Success Messgae");
                }
                else if (msg.d == "-100") {
                    jAlert("Error Ocuured Please try Again", "Information Messgae");
                }
                else {
                    jAlert("Error Ocuured Please try Again", "Information Messgae");
                }
            },
            error: function (msg) {
                jAlert("Error Ocuured Please try Again", "Information Messgae");
            }
        });
    }

</script>
<%--======================================================================HTML================================================================================--%>
<%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Leave Destruction </span>--%>
    <table style="width: 70%;" class="data-table" id="table1" align="center"
        border="0">
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary" id="btnSubmit" value="DESTROY LEAVE" onclick="DestroyLeave();" /> 
                <input type="button" class="btn btn-primary" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" /> 
            </td>
        </tr>
   </table>
</asp:Content>

