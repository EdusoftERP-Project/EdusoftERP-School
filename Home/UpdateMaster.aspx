<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="UpdateMaster.aspx.cs" Inherits="Home_UpdateMaster"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript" src="../Javascript/jquery.alerts.js"></script>

    <script type="text/javascript" language="javascript">
    $(document).ready(function() 
     {   
     onclickMenu(17);
         BindYear();
    });
    function fnupdate() {
    
        if($('#ddlyear option:selected').val()=="0"){
            jAlert('Please select acadmic year to update master', 'Information Message', 
                function(r) {  
                    $('#ddlyear').focus();
                });
                return;
        }
        $.ajax({
            type: "POST",
            url: "UpdateMaster.aspx/UpdateMaster",
            data: "{Year:'"+$('#ddlyear option:selected').val()+"'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function(msg) {
                jAlert('Masters updated', 'Information Message', 
                function(r) {  
                
                });
            },
            error: function() {
            jAlert('Loading Error', 'Error Message', function(r) {  }); 
            }
        });
    }
    function BindYear()
     {
        $.ajax(
         {
             type: "POST",
             url: "../MasterPage/Default.aspx/GetAcadmicYear",
             data: "{}",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function(msg) {
                 $('#ddlyear').get(0).options.length = 0;
                 $('#ddlyear').get(0).options[0] = new Option("Select", "0");
                 $.each(msg.d, function(index, item) {
                     $('#ddlyear').get(0).options[$('#ddlyear').get(0).options.length] = new Option(item.Acadmicyear, item.ID);
                 });
             },
             error: function() {
                 alert("Failed to load group name.");
             }
         });
     }

    </script>
    <span style="color: maroon; font-family: Book Antiqua; font-size: small;" id="SpanTitle">
            Administrator Tools >> Update Bulk Masters</span>
    <div class="header">
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1">
            
            <tr>
                <td align="right" class="Label">
                    Acadmic Year&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddlyear" style="width: 130px;">
                    </select>
                </td>
            </tr>
            <tr>
           
                <td align="center" colspan="2">
                    <input class="button" id="btnsubmit" value="Update Master" type="button"
                        onclick="fnupdate();" style="width: 200px;" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
