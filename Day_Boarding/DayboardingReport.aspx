<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="DayboardingReport.aspx.cs" Inherits="Reports_DayboardingReport" %>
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
         GetAcadmicyear();
            //debugger;
            $('#BusTable').hide();
            fngetbatchcode("3");
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
        });

        function fngetdata() {
            debugger;
            delete ('DayBoarding');
            $.ajax({
                type: "POST",
                data: "{Academic_year: '" + $('#ddlacadmicyear option:selected').val() + "', BatchCode:'" + $('#ddlbatch option:selected').text() + "', ClassID:'" + $('#ddlclass option:selected').val() + "' , Division:'" + $('#ddldivision option:selected').text() + "'}",
                url: "DayboardingReport.aspx/GetDayboardingregistration",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#DayBoarding').show();
                                addTableRow('#DayBoarding', msg);
                                $('#btnview').prop('disabled', null);
                                $('#btndownload').prop('disabled', null);
                                
                          
                                $('#wait').hide();
                            }
                            else {
                                $('#btnview').attr('disabled', 'disabled');
                                $('#wait').hide();
                                jAlert('Record is not there.', 'Alert', function (r) {
                                    $('#ddlbatch').focus();
                                });
                            }
                        }
                        else {

                            $('#btnview').attr('disabled', 'disabled');
                            $('#wait').hide();
                            jAlert('Record is not there.', 'Alert', function (r) {
                                $('#ddlbatch').focus();
                            });
                        }
                    }

                }
            });
        }

        function addTableRow(jQtable, msg, item) {
            debugger;
            //            $('#btnaddemail').show();
            //            $('#btnaddmobile').show();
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
                    for (var i = 0; i < 10; i++) {
                        debugger;
                        switch (i) {
                            case 0:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].UserCount;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:30%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            
                            case 5:
                                tds += "<td style='width:10%;'align='right' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:10%;' align='left'>";
                                tds += msg.d[z].Destination;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:10%;' align='right'>";
                                tds += msg.d[z].Amount;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:10%;' align='center'>";
                                tds += msg.d[z].ContactNo;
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

                            tds += "<td colspan='8' align='center'>TOTAL";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;' align='right' >";
                            tds += msg.d[msg.d.length - 1].GrandTotal+".00";
                            tds += "</td>";
                            break;
                        
                        case 3:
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
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (var i = 1; i < rowCount; i++) {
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
            $.ajax({
                type: "POST",
                data: "{}",
                url: "DayboardingReport.aspx/GetAcadmicyear",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlacadmicyear").empty();
                    $("#ddlacadmicyear").append("<option value='0'>SELECT</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlacadmicyear").append("<option value='" + obj.CompanyCode + "'>" + obj.acadmicyear + "</option>");
                    });
                },
                
            });
        }

        function ShowmodaldialogueBox() {
            $.ajax({
                type: "POST",
                url: "DayboardingReport.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=Studentdayboardingregister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function () {
                    // alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }

           function fngetexcel() {
            debugger;
         
                window.location = 'DayboardingReport.aspx?Heading=Student Bus Register&Name=Student Bus Register';
            
        }   


    </script>
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
             Day Boarding >> Fee Collection Report </span>
        <div class="header" style=" display:none; padding-left:0%;background-color:#060613">
        <table align="center" style="font-size: 16px;">
        <tr>
         <td style="display:none;">
            <a href="StudentregistrationforBus_Dayboarding.aspx" > 
            <input type="radio" value="9" id="rbtmonth"  class="inputRadio" 
                    name="menu" onclick="window.open('StudentregistrationforBus_Dayboarding.aspx','_self');" />&nbsp;&nbsp; BUS</a>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
           </td>
           
            <td>
            <a href="DayboardingReport.aspx">
            <input type="radio" value="3"  id="rbtcomputer" class="inputRadio" checked="checked"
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
                    <select id="ddlacadmicyear" style="width: 134px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>

                <td class="Label" align="right" style="width: 15%;">
                    Section
                </td>
                <td style="width: 35%;">
                    <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                </tr>
            <tr>
                <td class="Label" align="right" style="width: 35%;">
                    Standard
                </td>
                <td align="left" style="width: 15%;">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            
                <td align="right" class="Label" style="width: 15%;">
                    Division
                </td>
                <td style="width: 35%;">
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
            <tr>
              
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display" type="button" disabled="disabled"  onclick="ShowmodaldialogueBox();" />
                       <input class="button" id="btndownload" value="Excel" type="button" onclick="fngetexcel();"  disabled="disabled" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
    
        <table id="DayBoarding" align="center" class="data-table" style="width: 100%;">
           <tr>
<td colspan="9" style="text-align: center;font-size: 14pt;"><span>STUDENT BOARDING REGISTRATION</span></td>
</tr>
<tr>
<td style="width:10%; color:Blue;"><b>Sr No.</b></td>
<td style="width:10%; color:Blue;"><b>Registration Date</b></td>
<td style="width:10%; color:Blue;"><b>Student Code</b></td>
<td style="width:20%; color:Blue;"><b>Student Name</b></td>
<td style="width:10%; color:Blue;"><b>Standard / Division</b></td>
<td style="width:10%; color:Blue;"><b>Roll Number</b></td>


<td style="width:10%; color:Blue;"><b>Boarding Type</b></td>
<td style="width:10%; color:Blue;"><b>Monthly Fee</b></td>
<td style="width:10%; color:Blue;"><b>Contact No.</b></td>
</tr>
        </table>
        
        
        
    </div>
    
</asp:Content>