<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="VendorList.aspx.cs" Inherits="Stock_VendorList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script type="text/javascript">
    $(document).ready(function () {
        debugger;
        $('#btnview').attr('disabled', 'disabled');
        GetVendorName();



          });

    function Getdata() {
        $('#wait').show();
              //              $("#btnSubmit").click(function () {
              $('#btnSubmit').attr('disabled', 'disabled');
              $('#btnview').attr('disabled', null);
                  debugger;
                  var url, data;

                  url="VendorList.aspx/DisplayData";
                  data="{VendorName: '" + $('#ddlvendorname option:selected').val() + "'}";

                  $.ajax({

                      type: "POST",
                      url: url,
                      data: data,
                      contentType: "application/json;charset=utf-8",
                      dataType: "json",
                      success: function (msg) {
                          debugger;
                          $('#autocompleteTable').find("tbody").empty();
                          $('#wait').hide();
                          var Data = JSON.parse(msg.d);
                          $.each(Data, function (index, obj) {
                              $('#autocompleteTable').show();
                              // $("#autocompleteTable").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.ProductType + "</td><td>" + obj.Date + "</td><td>" + obj.Quantity + "</td><td>" + obj.Total + "</td><td>" + obj.Vender_Name + "</td></tr>");
                              $("#autocompleteTable").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + (obj.Vender_Name).toUpperCase() + "</td><td>" + (obj.Address).toUpperCase() + "</td><td>" + (obj.Email) + "</td><td>" + (obj.Purpose).toUpperCase() + "</td><td>" + obj.contact + "</td></tr>");
                          });
                      },
                      error: function (msg) {
                          jAlert('Please Select Vendor', 'Information Message', function (r) {
                              $('#wait').hide();
                          });
                      }
                      //                       error: function (msg) {
                      //                jAlert('Vendors Cannot Be Added', 'Error Message', function (r) {

                      //                });

                  });



          }
      


    function GetVendorName() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "VendorList.aspx/GetVendorName1",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $('#ddlvendorname').empty();
             
                $('#ddlvendorname').append("<option value='1'>YYY</option>")
                $.each(JSON.parse(msg.d), function (index, obj) {
                    $('#ddlvendorname').append("<option value='" + obj.ID + "'> " + obj.Vender_Name + "</option>");
                });
            },
            error: function (msg) {
                jAlert('Vendors Cannot Be Added', 'Error Message', function (r) {

                });
            }
        });
    }

    
//     function addTableRow(jQtable, msg) {
//         debugger;
//         var table = document.getElementById(jQtable.replace('#', ''));
//         jQtable = $(jQtable);
//         for (var z = 0; z < msg.d.length; z++) {
//             var count = table.rows.length;
//             jQtable.each(function () {
//                 var $table = $(this);
//                 // Number of td's in the last table row         
//                 var n = $('tr:last td', this).length + 1;
//                 var tds;
//                 if (((count) % 2) === 0)
//                     tds = "<tr class='odd'>";
//                 else
//                     tds = "<tr class='even'>";

//                 for (var i = 0; i < n; i++) {

//                     switch (i) {
//                         case 0:
//                             tds += "<td style='width:5%;'align='center'>";
//                             tds += count;
//                             tds += "</td>";
//                             break;
//                         case 1:
//                             tds += "<td style='width:25%;'align='center' >";
//                             tds += msg.d[z].SurName;
//                             tds += "</td>";
//                             break;
//                         case 2:
//                             tds += "<td style='width:25%;'align='center' >";
//                             tds += msg.d[z].Subject;
//                             tds += "</td>";
//                             break;

//                             break;
//                         case 3:
//                             tds += "<td style='width:25%;'align='center' >";
//                             tds += msg.d[z].Tele_No;
//                             tds += "</td>";
//                             break;

//                         case 4:
//                             tds += "<td style='width:25%;'align='center' >";
//                             tds += msg.d[z].Access;      //  Email
//                             tds += "</td>";
//                             break;
//                         case 5:
//                             tds += "<td style='width:25px;' align='center' >";
//                             tds += msg.d[z].Address;
//                             tds += "</td>";
//                             break;
//                         case 6:
//                             tds += "<td style='width:25px;' align='center' >";
//                             tds += msg.d[z].result;        // Purpose
//                             tds += "</td>";
//                             break;
//                     }
//                 }
//                 tds += '</tr>';
//                 if ($('tbody', this).length > 0) {
//                     $('tbody', this).append(tds);
//                 }
//                 else {
//                     $(this).append(tds);
//                 }
//             })
//         }
//     }

//     function deleteRow(tableID) {
//         try {
//             var table = document.getElementById(tableID);
//             var rowCount = table.rows.length;

//             for (var i = 1; i < rowCount; i++) {
//                 var row = table.rows[i];

//                 table.deleteRow(i);
//                 rowCount--;
//                 i--;
//             }
//         }
//         catch (e) {
//             alert(e);
//         }
//     }


     function cleardata() {
//         $('#txtstartdate')[0].value = "";
//         $('#txtenddate')[0].value = "";
         deleteRow('autocompleteTable');
     }


     function ShowmodaldialogueBox() {
         debugger;
         $('#btnview').attr('disabled', 'disabled');
         $('#btnSubmit').attr('disabled', 'disabled');
         $.ajax({
             type: "POST",
             url: "VendorList.aspx/ViewFile",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function () {
                 window.open('../reports/ReportViewer.aspx?FileName=VendorList.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
             },
             error: function () {
                 $('#btnview').attr('disabled', 'disabled');
             }
         });
     }



</script>

<%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
      <b>Stock >>Vendor List </b> </span>--%>
<%--<span style="color:Maroon; font-family:Book Antiqua; font-size:medium;" id="spantitle">Stock >>Vendor List</span>--%>

<div class="header" style="padding-left: 0%; background-color: #060613; display:none;">
        <table align="center" style="font-size: 16px;">
        </table>
    </div>
    <div>
    <table style="width: 100%;" class="data-table" id="tableAddition" align="center"
        border="0">
    <tr>
        <td style="vertical-align: middle;text-align: right;width: 157px;">
        Select Vendor Name:
        <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
        </td>
        <td style="vertical-align: middle; text-align: right; width:40px;">
         <select style="height: 30px; line-height: 30px; width: 135px;" class="form-control input-sm" id="ddlvendorname">
                   <%-- <option value="0" >selected</option>
                    <option value="1" >YYY</option>--%>
                </select>
        </td>
    </tr>
    <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-success" id="btnSubmit" value="Submit" onclick="Getdata();" />
                <input class="btn btn-primary" id="btnview" value="Display File" type="button" onclick="ShowmodaldialogueBox();" />
                <input type="button" class="btn btn-primary" id="btnClear" value="Clear" onclick="location.reload();" />
                <input type="button" class="btn btn-danger" id="btnExit" value="Exit" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    <%--<tr>
        <td style="vertical-align: middle; text-align: right; width:18px;">
        Date
         <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
        </td>
        <td style="vertical-align: middle; text-align: right; width:18px;">
              <input type="text" class="form-control input-sm" id="txtDate" />        
        </td>
    </tr>--%>
    </table>
    </div>
    <table id="autocompleteTable" class="table table-condensed table-bordered data-table"
        align="center" style="width: 100%; display: none;">
        <thead>
            <tr style="color:Blue; font-weight:bold;">
                <td style="width: 5%;" align="left">
                    Sr No
                </td>
               
                <td style="width: 5%;" align="left">
                    Vendor Name
                </td>
                <td style="width: 5%;" align="left">
                    Address
                </td>
                <td style="width: 5%;" align="left">
                    Email
                </td>
                <td style="width:5%" align="left">
                Purpose
                </td>
                 <td style="width: 5%;" align="left">
                    Contact Number
                </td>
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
    <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>
</asp:Content>

