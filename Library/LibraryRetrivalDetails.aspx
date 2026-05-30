<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="LibraryRetrivalDetails.aspx.cs" Inherits="Library_LibraryRetrivalDetails" %>

<%--<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">--%>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
<script src="../Javascript/json2.js" type="text/javascript"></script>
<script src="../Javascript/jquery-1.7.1.min.js" type="text/javascript"></script>
<script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
<script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
<script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
<script src="../Javascript/jquery.ajax_upload.0.6.min.js" type="text/javascript"></script>
<link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
<link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
<script src="../Javascript/jquery.inputmask.js" type="text/javascript"></script>

<%--===============================================================JavaScript==========================================================================--%>
<script type="text/javascript" language="javascript">
    $(document).ready(function () {
        $('input').attr('disabled', true);
        $("#row1").hide();
        $("#row2").hide();
        getDetail();
    });

    function getDetail() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{AccessionNo:'" + $("#hiddenId")[0].value + "'}",
            url: "LibraryRetrivalDetails.aspx/GetDetails",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $("#txtaccession").val(JSON.parse(msg.d)[0].BookCode);
                $("#txtrack").val(JSON.parse(msg.d)[0].Rack_Name);
                $("#txtbooktype").val(JSON.parse(msg.d)[0].booktype);
                $("#txtcategory").val(JSON.parse(msg.d)[0].Category_Name);
                $("#txttitle").val(JSON.parse(msg.d)[0].BookTitle);
                $("#txtstatus").val(JSON.parse(msg.d)[0].status);
                $("#txtauthor").val(JSON.parse(msg.d)[0].Author);
                $("#txtpublication").val(JSON.parse(msg.d)[0].Publication_Name);
                $("#txtedition").val(JSON.parse(msg.d)[0].Edition);
                //$("#txtnewtitle").val(JSON.parse(msg.d)[0].new_title);
                $("#txtsource").val(JSON.parse(msg.d)[0].source);
                $("#txtpage").val(JSON.parse(msg.d)[0].pages);
                $("#txtbillno").val(JSON.parse(msg.d)[0].bill_no);
                $("#txtbilldate").val(JSON.parse(msg.d)[0].Bill_date);
                $("#txtprice").val(JSON.parse(msg.d)[0].Rate);
                $("#txtdepartment").val(JSON.parse(msg.d)[0].Department_Name);

                AvailStatus();
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                });
                return;
            }

        });
    }

    function AvailStatus() { 
     debugger;
     $.ajax({
         type: "POST",
         data: "{AccessionNo:'" + $("#hiddenId")[0].value + "'}",
         url: "LibraryRetrivalDetails.aspx/CheckAvailability",
         contentType: "application/json;charset=utf-8",
         dataType: "json",
         success: function (msg) {
             debugger;
             if (msg.d.length > 0) {
                 $("#statuslabel").html("ISSUED");
                 $("#row1").show();
                 $("#row2").show();

                 $("#issueby")[0].value = msg.d[0].Subject;
                 $("#txtIssueName")[0].value = msg.d[0].Name;
                 $("#txtissuedate")[0].value = msg.d[0].Date;
                 $("#txtduedate")[0].value = msg.d[0].Datenew;
             }
             else {
                 $("#statuslabel").html("AVAILABLE");
             }
         },
         error: function (msg) {
         }
     });
    }

</script>
<%--===============================================================Html==========================================================================--%>

<input type="hidden" id="hiddenId" enableviewstate="true" class="pageHead" value="<%= Session["AccessionNo"]%>"/>
<input type="hidden" value="Library" class="pageHead" />

<%--<span id="SpanTitle" style="color:Maroon; font-family:Book Antiqua; font-size:medium;">
Library >> Library Retrival Details
</span>--%><br />

<div>
<table id="table" class="table table-bordered" style="width:90%;">
<tr>
<td align="right">
ACCESSION NO
</td>
<td>
<input type="text" id="txtaccession" class="form-control input-sm"/>
</td>
<td align="right">
Bill No
</td>
<td>
<input type="text" id="txtbillno" class="form-control input-sm"/>
</td>
<td align="right">
Bill Date
</td>
<td>
<input type="text" id="txtbilldate" class="form-control input-sm"/>
</td>
</tr>

<tr>
<td align="right">
RACK NO
</td>
<td>
<input type="text" id="txtrack" class="form-control input-sm"/>
</td>
<td align="right">
BOOK TYPE
</td>
<td>
<input type="text" id="txtbooktype" class="form-control input-sm"/>
</td>
<td align="right">
BOOK CATEGORY
</td>
<td>
<input type="text" id="txtcategory" class="form-control input-sm"/>
</td>
</tr>

<tr>
<td align="right">
BOOK TITLE
</td>
<td>
<input type="text" id="txttitle" class="form-control input-sm"/>
</td>
<td align="right">
BOOK STATUS
</td>
<td>
<input type="text" id="txtstatus" class="form-control input-sm"/>
</td>
<td align="right">
AUTHOR
</td>
<td>
<input type="text" id="txtauthor" class="form-control input-sm"/>
</td>
</tr>

<tr>
<td align="right">
PRICE OF BOOK
</td>
<td>
<input type="text" id="txtprice" class="form-control input-sm" />
</td>
<td align="right">
SOURCE
</td>
<td>
<input type="text" id="txtsource" class="form-control input-sm"/>
</td>
<td align="right">
PAGE
</td>
<td>
<input type="text" id="txtpage" class="form-control input-sm"/>
</td>
</tr>

<tr>
<td align="right">
PUBLICATION
</td>
<td>
<input type="text" id="txtpublication" class="form-control input-sm" />
</td>
<td align="right">
EDITION
</td>
<td>
<input type="text" id="txtedition" class="form-control input-sm" />
</td>
<td align="right">
DEPARTMENT
</td>
<td>
<input type="text" id="txtdepartment" class="form-control input-sm" />
</td>
</tr>
</table>


<table id="table1" class="table table-bordered" style="width:90%;">
<tr>
<td align="center" colspan='4' ">
STATUS - <label style='font-weight:bold;color:Red;' id='statuslabel'></label>
</td>
</tr>
<tr id='row1'>
<td align="right" style="width:20%;">
Issued By
</td>
<td style="width:20%;">
<input type="text" id="issueby" class="form-control input-sm"/>
</td>
<td align="right" style="width:20%;">
Name
</td>
<td style="width:40%;">
<input type="text" id="txtIssueName" class="form-control input-sm"/>
</td>
</tr>

<tr id='row2'>
<td align="right" style="width:20%;">
Issued Date
</td>
<td style="width:20%;">
<input type="text" id="txtissuedate" class="form-control input-sm"/>
</td>
<td align="right" style="width:20%;">
Due Date
</td>
<td style="width:40%;">
<input type="text" id="txtduedate" class="form-control input-sm"/>
</td>
</tr>


</table>

</div>
</asp:Content>

