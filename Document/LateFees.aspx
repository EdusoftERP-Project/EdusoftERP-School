<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="LateFees.aspx.cs" Inherits="Document_LateFees" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script type="text/javascript" language="javascript">
    $(document).ready(function () {
        fngetbatchcode("3");
        $('#ddlclass').change(function () {
            fngetStandard($('#ddlbatch option:selected').text());      
         });
    });
    function insert() {
        $.ajax({
            type: "post",
            url: "LateFees/insertrecords",
            data: "{}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
            },
            error: function () {
            }

        });
    }
</script>

<span style="color:Maroon; font-family:@MS UI Gothic;">Documents>>Late Payment Register</span>
<table class="data-table" width="100%;" id="table" >
<tr>
<td class="Label" align="right" style="width: 359px">
   Section&nbsp;&nbsp;
</td>
<td align="left" style="width:359px;">
   <select id="ddlbatch" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>

</td>
</tr>
<tr>
  <td class="Label" align="right" style="width: 359px">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 66px">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
</tr>
<tr>
 <td class="Label" align="right" style="width: 359px">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 66px">
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
</tr>
<tr>
<td class="Label" align="right" style="width: 359px">
                    Student&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 66px">
                    <select id="txtstudent" style="width: 140px;" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
</tr>
<tr>
    
<td colspan="6" align="center">
<input id="btnsubmit"  type="button" value="Submit" onclick="inseret();" />
<input id="btnclear"  type="button" value="Clear" />
<input id="txtexit" type="button" value="Exit" onclick="widnow.location='../home/home.aspx'" />
</td>
</tr>
</table>

</asp:Content>

