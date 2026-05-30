<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="tetsing.aspx.cs" Inherits="Entry_tetsing" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script type="text/javascript">

    function funget() {
        debugger;
        var ranjeet = [
    $('#txtid')[0].value,
    $('#Text1')[0].value,
   $('#Text2')[0].value,
   ];
        var ranjee1 = JSON.stringify({ ilist: ranjeet });

        $.ajax({
            type: "POST",
            data: ranjee1,
            url: "tetsing.aspx/insertnews",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                $('#wait').hide();
                if (msg != null) {
                    if (msg.d != "" && msg.d != null) {
                        if (msg.d == "100") {
                            jAlert('Record save successfully', 'Information Message', function (r) {
                            });
                        }
                        if (msg.d == "101") {
                            jAlert('Record Update successfully', 'Information Message', function (r) {
                            });
                        }
                    }
                }
            },
            error: function (r) {
                $('#wait').hide();
                jAlert('Error Description' + r.d, 'Error Message');
            }
        });
    }


</script>

    <table style="width: 70%;" class="data-table" id="tableAdd" align="center"
        border="0">
        <tr id="hiddendemo">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                ID
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtid"
                   />
            </td>
        </tr>
             <tr id="Tr1">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                ID
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="Text1"
                    />
            </td>
        </tr>

     <tr id="Tr2">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                ID
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="Text2"
                    />
            </td>
        </tr>
        </tr>
        </table>
            <tr>
                        <input type="button" style=" font-family:Book Antiqua;" class="btn btn-success" id="btnSubmit" value="Submit" onclick="funget();" />
                         </tr>
</asp:Content>

