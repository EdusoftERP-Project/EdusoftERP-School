<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StudentregistrationforBus_Dayboarding.aspx.cs" Inherits="Reports_StudentregistrationforBus_Dayboarding" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style>
          a
          {
      	    color:#E8FAFA;
          }
          a:hover 
          {
      	    color:#ABD5DA;
      	    text-decoration:none;
          }
    </style>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
        debugger;
            $('#wait').hide();
            GetAcadmicyear();
            //debugger;
            $('#BusTable').hide();
          //  fngetbatchcode("3");
            fngetStandard();
            fngetbus('<%=Session["Year"]%>');
//            $('#ddlbatch').bind('change', function () {
//                if ($(this).val() != "0") {
//                    fngetStandardbus();
//                }
//            });
       $('#ddlacadmicyear').bind('change', function () {
                if ($(this).val() != "0") {
                  fngetbus($('#ddlacadmicyear option:selected').val() );
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                   // fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                    fngetDivisonbus( $('#ddlclass option:selected')[0].text);
                }
            });
        });
         function fngetStandard() {
            debugger;
            $.ajax({
                type: "POST",
                url: "StudentregistrationforBus_Dayboarding.aspx/GetStandard",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlclass').children('option').remove();
                        $("#ddlclass").append('<option value="0">YYY</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlclass").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });
        }
        function fngetDivisonbus(standard) {

            $.ajax
            ({
                type: "POST",
                url: "StudentregistrationforBus_Dayboarding.aspx/GetDivision",
                data: "{classname:'" + standard + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    if (msg.d.length > 0) {
                           $('#ddldivision').children('option').remove();
                        $('#ddldivision').get(0).options.length = 0
                        $('#ddldivision').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddldivision').get(0).options[$('#ddldivision').get(0).options.length] = new Option(item.Division, item.strClass);
                        });
                        $('#ddldivision').focus();
                    }else{
                      //$('#ddldivision').children('option').remove();
                       $('#ddldivision').get(0).options.length = 1
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Error Message', function (r) {
                        $('#ddldivision').focus();
                    });
                    return;
                }
            });
        }

        function fngetdata() {
        deleteRow('BusTable');
            $('#wait').show();
            debugger;
       
            $.ajax({
                type: "POST",
                data: "{Academic_year: '" + $('#ddlacadmicyear option:selected').val() + "',Serialno:'" + $('#ddlserialno option:selected').text() + "', ClassID:'" + $('#ddlclass option:selected').val() + "' , Division:'" + $('#ddldivision option:selected').text() + "'}",
                url: "StudentregistrationforBus_Dayboarding.aspx/Getbusregistration",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                          //  deleteRow('BusTable');
                                $('#BusTable').show();
                                
                                addTableRow('#BusTable', msg);
                                $('#btnview').prop('disabled', null);
                                $('#btndownload').prop('disabled', null);
                                $('#wait').hide();
                            }
                            else {
                                $('#btnview').attr('disabled', 'disabled');
                                $('#wait').hide();
                                jAlert('Record is not there.', 'Information Message', function (r) {
                                    $('#ddlserialno').focus();
                                });
                            }
                        }
                        else {

                            $('#btnview').attr('disabled', 'disabled');
                            $('#wait').hide();
                            jAlert('Record is not there.', 'Information Message', function (r) {
                                $('#ddlserialno').focus();
                            });
                        }
                    }
                }
            });
        }

        function addTableRow(jQtable, msg, item) {
        debugger;
//            $('#btnaddemail').show(); BUS REGISTRATION REPORT
//            $('#btnaddmobile').show();
            var table = document.getElementById(jQtable.replace('#', ''));
            
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                var l=$('tr:last td',this).length+1;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < 15; i++) {
                        debugger;
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%; padding:1px;'align='center' >";
                                tds += "<input type='checkbox' id='"+msg.d[z].StudentCode+"'>";
                                tds += "</td>";
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].UserCount;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:4%;  ' align='left'>";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:4%; 'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:40%;padding:1px;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;padding:1px;'align='center' >";
                               if (msg.d[z].FatherMobile != " " || msg.d[z].FatherMobile != "0" ||msg.d[z].FatherMobile != ""||msg.d[z].FatherMobile != null) 
                               { tds += msg.d[z].FatherMobile + "(F)<br>"; } else{tds += msg.d[z].FatherMobile ;}
                                if (msg.d[z].MotherMobile != " " || msg.d[z].MotherMobile != "0" ||msg.d[z].MotherMobile != ""||msg.d[z].MotherMobile != null) 
                                { tds += msg.d[z].MotherMobile + "(M)<br>"; }else{tds += msg.d[z].MotherMobile }
                                if (msg.d[z].ContactNo != " " || msg.d[z].ContactNo != "0"||msg.d[z].ContactNo != ""||msg.d[z].ContactNo != null) 
                                { tds += msg.d[z].ContactNo + "(S)"; }else{tds += msg.d[z].ContactNo }
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;padding:1px;'align='center' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:20%;' align='left'>";
                                tds += msg.d[z].School;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:40%;padding-left:1px;' align='right'>";
                                tds += msg.d[z].Remarks + " To "+msg.d[z].Remark1;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:10%;' align='right'>";
                                tds += msg.d[z].tablename;
                                tds += "</td>";
                                break;
                           case 9:
                                tds += "<td style='width:10%;' align='right'>";
                                tds += msg.d[z].Destination;
                                tds += "</td>";
                                break;
                                case 10:
                                tds += "<td style='width:5%;' align='right'>";
                                tds += msg.d[z].CreditPoint;
                                tds += "</td>";
                                break;
                                 case 11:
                                tds += "<td style='width:5%;' align='right'>";
                                tds += msg.d[z].TotalFeeNEW;
                                tds += "</td>";
                                break;
                                 case 12:
                                tds += "<td style='width:5%;' align='right'>";
                                tds += msg.d[z].TotalBatchFee;
                                tds += "</td>";
                                break;
                                    case 13:
                                tds += "<td style='width:5%;' align='right'>";
                                tds += msg.d[z].Present;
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
            jQtable.each(function () {
                var $table = $(this);
                // Number of td's in the last table row         
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";

                for (var i = 0; i < n; i++) {
                    switch (i) {
                        case 1:

                            tds += "<td colspan='12' align='center'>TOTAL";
                            tds += "</td>";
                            break;
                         case 2:
                            tds += "<td style='width:5%;' align='right' >";
                            tds += msg.d[msg.d.length - 1].monthfee+".00";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;' align='right' >";
                            tds += msg.d[msg.d.length - 1].GrandTotal+".00";
                            tds += "</td>";
                            break;
                        
                        case 4:
                            tds += "<td style='width:5%' align='center'>";
                            tds += "</td>";
                    }
                }
                tds += '</tr>';
                //total
                if ($('tbody', this).length > 0) {
                    $('tbody', this).append(tds);
                }
                else {
                    $(this).append(tds);
                }
            });
        }
        
        function deleteRow(tableID) {
        debugger;
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (var i = 2; i < rowCount; i++) {
                    var row = table.rows[i];

                    table.deleteRow(i);
                    rowCount--;
                    i--;
                }
            }
            catch (e) {
                alert(e);
            }
        }

        function GetAcadmicyear() {
        debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "StudentregistrationforBus_Dayboarding.aspx/GetAcadmicyear",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                debugger;
                    $("#ddlacadmicyear").empty();
                  //  $("#ddlacadmicyear").append("<option value='0'>SELECT</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlacadmicyear").append("<option value='" + obj.CompanyCode + "'>" + obj.acadmicyear + "</option>");
                    });
                      $.each(JSON.parse(msg.d), function (index, obj) {
                                    if (obj.Isselected) {
                                        $('#ddlacadmicyear').val(obj.CompanyCode);
                                    }
                               });
                },
                
            });
        }

        function ShowmodaldialogueBox() {
            $('#wait').show();
            $.ajax({
                type: "POST",
                url: "StudentregistrationforBus_Dayboarding.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=Studentbusregister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                },
                error: function () {
                    // alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }
           function fngetbus(year) {
            debugger;
            $.ajax({
                type: "POST",
                url: "StudentregistrationforBus_Dayboarding.aspx/getbus",
                data: "{year:'"+year+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlserialno').children('option').remove();
                        $("#ddlserialno").append('<option value="0">YYY</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlserialno").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                        }

                    }else{
                             $('#ddlserialno').get(0).options.length = 1
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });
        }

    </script>
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
             Transport >> Registration Report</span>--%>
        <div class="header" style=" display:none; padding-left:0%;background-color:#060613">
        <table align="center" style="font-size: 16px;">
        <tr>
         <td>
            <a href="StudentregistrationforBus_Dayboarding.aspx" > 
            <input type="radio" value="9" id="rbtmonth"  class="inputRadio" checked="checked"
                    name="menu" onclick="window.open('StudentregistrationforBus_Dayboarding.aspx','_self');" />&nbsp;&nbsp; BUS</a>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
           </td>
           
            <td style="display:none;">
            <a href="DayboardingReport.aspx">
            <input type="radio" value="3"  id="rbtcomputer" class="inputRadio" 
                   name="menu" onclick="window.open('DayboardingReport.aspx','_self');" />&nbsp;&nbsp; DAY BOARDING</a>&nbsp;&nbsp;
            </td>
           
           </tr>
           </table>
           </div>
    <div class="form">
        <table width="100%" id="table1" class="data-table">
            <tr>
            <td align="right" class="Label" style="width: 35%">
                    Academic Year
                </td>
                <td style="width: 15%">
                    <select id="ddlacadmicyear" style="width: 140px;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 15%;">
                    Bus Serial No.
                </td>
                <td style="width: 35%;">
                    <select id="ddlserialno" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
                </tr>
            <tr>
                <td class="Label" align="right" style="width: 35%;">
                    Standard
                </td>
                <td align="left" style="width: 15%;">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
            
                <td align="right" class="Label" style="width: 15%;">
                    Division
                </td>
                <td style="width: 35%;">
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td colspan="4" align="left">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Print" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <%--<input class="button" id="btndownload" value="DownLoad File" type="button" onclick="fngetdataexcel();"
                        disabled="disabled" />--%>
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
    
        <table id="BusTable" align="center" class="data-table" style="width: 100%;">
           <tr>
<td colspan="15" style="text-align: center;font-size: 14pt;"><span>BUS STUDENT LIST</span></td>
</tr>
<tr>
<td style="width:5%; color:Blue;padding:1px;" align="center"></td>
<td style="width:5%; color:Blue;padding:1px;" align="center"><b>SR NO.</b></td>
<td style="width:4%; color:Blue;padding:1px;" align="center"><b>STUDENT CODE</b></td>
<td style="width:4%; color:Blue;padding:1px;" align="center"><b>STD/DIV/RN</b></td>
<td style="width:40%; color:Blue;" text-align="left"><b>STUDENT'S NAME</b></td>
<td style="width:10%; color:Blue;padding:1px;" align="center"><b>CONTACT NO.</b></td>
<td style="width:5%; color:Blue;padding:1px;" align="center"><b>DATE OF ADMISSION</b></td>
<td style="width:5%; color:Blue;padding:1px;" align="center"><b>BUS SERVICE START DATE</b></td>
<td style="width:40%; color:Blue; padding-left:22px;padding-right:32px;word-wrap:break-word;" align="center"><b>BUS SERVICE PERIOD</b></td>
<td style="width:5%; color:Blue;padding:1px;" align="center"><b>TOTAL MONTH</b></td>
<td style="width:5%; color:Blue;" align="center"><b>STOP NAME</b></td>
<td style="width:5%; color:Blue;padding:1px;" align="center"><b>DISTANCE FROM SCHOOL</b></td>
<td style="width:5%; color:Blue;padding:1px;" align="center"><b>MONTHLY BUS FARE</b></td>
<td style="width:5%; color:Blue;padding:1px;" align="center"><b>TOTAL BUS FARE</b></td>
<td style="width:5%; color:Blue;padding:1px;" align="center"><b>BUS SERIAL NO.</b></td>

</tr>
        </table>
              
    </div>
   





    <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="400" height="200" alt="Processing" />

        </div>
    </div>






</asp:Content>

