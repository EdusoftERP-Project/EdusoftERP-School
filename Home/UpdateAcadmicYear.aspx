<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="UpdateAcadmicYear.aspx.cs" 
Inherits="Home_UpdateAcadmicYear"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script type="text/javascript" src="../Javascript/jquery.alerts.js"></script>
<script type="text/javascript" language="javascript">
        function fnupdate() {
            $.ajax({
                type: "POST",
                url: "UpdateAcadmicYear.aspx/updateacadmicyear",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {

                      jAlert('Missing receipt updated', 'Information Message', function(r) {  });

                   
                },
                error: function() {
                jAlert('Loading Error', 'Error Message', function(r) {  }); 
                }
            });
          
        }

</script>
<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Administrator>>Update Acadmic Year</span>
 <div id="breadcrumb">
        <ul class="crumbs">
            <li class="first"><a href="#" style="z-index: 9;"><span></span>HOME</a></li>
            <li><a href="#" style="z-index: 8;">UPDATE MISSING RECEIPT</a></li>
            <li><a href="#" style="z-index: 7;">*</a></li>
        </ul>
    </div>
    <div class="LeftColumn">
    </div>
    <div class="RightColumn">
        <table class="data-table" width="90%" id="table1">
            <tr>
                <td colspan="2" style="height: 5px;">
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td align="center">
                    <input class="button" id="btnsubmit" value="Update Missing Receipt" type="button" onclick="fnupdate();" style="width:200px;" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>

