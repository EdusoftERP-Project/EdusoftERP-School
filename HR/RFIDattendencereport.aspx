<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="RFIDattendencereport.aspx.cs" Inherits="HR_RFIDattendencereport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

 <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>
    <script type="text/javascript" src="../Javascript/jquery.alerts.js"></script>

     <script type="text/javascript" language="javascript">
         $(document).ready(function () {
             debugger;
             fngetgrop();
             //            
             $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
             $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
             $("#txtstartdate")[0].value = fngetDate();
             $("#txtenddate")[0].value = fngetDate();

             $("#txtstartdate").blur(function () {
                 if ($("#txtstartdate")[0].value == "") {
                     jAlert('Please Enter start date', 'Enter Start Date', function (r) {
                         $("#txtstartdate").focus();
                     });
                 }
                 else {
                     return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
                 }
             });
             $("#txtenddate").blur(function () {
                 if ($("#txtenddate")[0].value != "") {
                     if ($("#txtstartdate")[0].value == "") {
                         jAlert('Please Enter end date', 'Enter Start Date', function (r) {
                             $("#txtstartdate").focus();
                         });
                     }
                     else {
                         return validateDate($("#txtenddate")[0].value, $("#txtenddate"));
                     }
                 }
             });
             $("#txtstartdate").focus();

             function validateDate(FromDate, FieldName) {
                 if (FromDate != "") {
                     var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                     if (filter.test(FromDate)) {
                     }
                     else {
                         jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                             $(FieldName).focus();
                         });
                     }
                 }
             }

         });


        

         function ShowmodaldialogueBox() {
             debugger;

             var data = "";
             var url = "";
//             if ($('#ddlgroup option:selected').text() == "YYY" || $('#ddlgroup option:selected').text() == "Select")
//              {
//                 data = "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}";
//                 url = "RFIDattendencereport.aspx/ViewFile1";
//             }
//             else {
//                 data = "{}";
//                 url = "RFIDattendencereport.aspx/ViewFile";
             //             }
             data = "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}";
             url = "RFIDattendencereport.aspx/ViewFile";
             $.ajax({
                 type: "POST",
                 url: url,
                 data: data,
                 contentType: "application/json;charset=utf-8",
                 dataType: "json",
                 success: function () {
                     window.open('../reports/ReportViewer.aspx?FileName=DailyAttendenceRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                 },
                 error: function () {
                     // alert(msg.d);
                     $('#btndownload').attr('disabled', 'disabled');
                     $('#btnview').attr('disabled', 'disabled');
                 }
             });
         }

        

        function fngetgrop() {

            $.ajax
            ({
                type: "POST",
                url: "RFIDattendencereport.aspx/fngetgrop",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "', group:'" + $('#ddlgroup option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $.each(JSON.parse(msg.d), function (index, obj) {

                        $("#ddlgroup").append("<option value='" + obj.Description + "'>" + obj.Groupname + "</option>");

                        $('#btnsubmit').focus();
                    });
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Error Message', function (r) {
                        $('#ddlgroup').focus();
                    });
                    return;
                }
            });
        }


        function fngetdata() {
       


            debugger;

           // deleteRow('autocompleteTable');

           // $('#tabletotal').hide();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "', group:'" + $('#ddlgroup option:selected').text() + "'}",
                url: "RFIDattendencereport.aspx/GetDailyReport",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    if (msg.d.length > 0) {
                        //deleteRow('autocompleteTable');
                        $('#autocompleteTable').show();
                        //                        $('#hiddenstudentid')[0].value = msg.d[0].ID;
                        addTableRowDetails('#autocompleteTable', msg);
                        $('#ddlgroup').focus();
                        $('#btnsubmit').prop('disabled', true);
                        $('#btnview').prop('disabled', false);
                        $('#btndownload').prop('disabled', false);
                    }
                    else {
                        jAlert('Record not found', 'Error Message', function (r) {
                            $('#ddlgroup').focus();
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Error Message', function (r) {
                        $('#ddlgroup').focus();
                    });
                    return;
                }
            });
        }

         function addTableRowDetails(jQtable, msg) {
         debugger;
           // deleteRow('autocompleteTable');
            var Access = '<%= Session["Access"] %>';
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:7%;'align='left' >";
                                tds += msg.d[z].CreatedDate;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:7%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Time
                                tds += "</td>";
                                break;

                        }
                    }
                    tds += '</tr>';
                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }
                });
            }
           
        }



            
        
        </script>



<%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
             HR >> Staff RFID Attendnce Report </span>--%>


    <div class="form">
        <table width="100%" id="table1" class="data-table">
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Date From&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
                <td class="Label" align="right" style="width: 20%;">
                     Date TO&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtenddate" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
            </tr>
              <tr>
              
               <td colspan="2"  class="Label" align="right" style=' padding-left:80px;'>
                    Group&nbsp;&nbsp;
                </td>
             
                <td  colspan="2"  class="Label" align="left">
                    <select id="ddlgroup" style="width: 140px;">
                        <option value="0">YYY</option>
                    </select>
                </td>
            </tr>
             <tr>
                <td>
                </td>
                <td colspan="3" align="left">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                   <%-- <input class="button" id="btndownload" value="DownLoad File" type="button" onclick="fngetdataexcel();"
                        disabled="disabled" />--%>
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            </table>
             <table id="autocompleteTable" align="center" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 5%; text-align: center;">
                    <b>Sr No</b>
                </td>
                <td style="width: 10%; text-align: center;">
                    <b>Date</b>
                </td>
                <td style="width: 25%; text-align: center;">
                    <b>Staff Name</b>
                </td>
                <td style="width: 20%; text-align: center;">
                    <b>InTime</b>
                </td>
                <td style="width: 20%; text-align: center;">
                    <b>OutTime</b>
                </td>
                </tr>
                </table>
            </div>


</asp:Content>

