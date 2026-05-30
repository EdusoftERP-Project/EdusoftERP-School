<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="SalaryPayableReport.aspx.cs" Inherits="HR_SalaryPayableReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
   <script src="../Javascript/json2.js" type="text/javascript"></script>
   <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
   <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
   <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
   <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
   <script src="../Javascript/json2.js" type="text/javascript"></script>
   <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
   <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
   <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
   <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
   <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
   <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
<%--   <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
   <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
   <style type="text/css">
      .style1
      {
         width: 18%;
      }
      .style2
      {
         text-transform: uppercase;
         width: 10%;
      }
      .style3
      {
         position: relative;
         min-height: 1px;
         float: left;
         text-transform: uppercase;
         width: 18%;
         padding-left: 15px;
         padding-right: 15px;
         margin-left: 20px;
      }
      
      .ui-menu
      {
         list-style: none;
         padding: 2px;
         margin: 0;
         display: block;
         float: left;
      }
      .ui-menu .ui-menu
      {
         margin-top: -3px;
      }
      .ui-menu .ui-menu-item
      {
         margin: 0;
         padding: 0;
         zoom: 1;
         float: left;
         clear: left;
         width: 100%;
      }
      .ui-menu .ui-menu-item a
      {
         text-decoration: none;
         display: block;
         padding: .2em .4em;
         line-height: 1.5;
         zoom: 1;
      }
      .ui-menu .ui-menu-item a.ui-state-hover, .ui-menu .ui-menu-item a.ui-state-active
      {
         font-weight: normal;
         margin: -1px;
      }
       .even{background-color:#E5E4E2}
   </style>
   <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
  
<%--===============================================================JavaScript=============================================================================--%>

<script type="text/javascript" language="javascript">

    $(document).ready(function () {
        GetStaffList();
        GetPostList();

        $('#txtdate')[0].value = fngetDate();
        $('#txtdate').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });
        $("#btnDisplay").attr('disabled', 'disabled');
    });

    function GetStaffList() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "StaffAttendanceRegister.aspx/GetStaffList",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                $("#ddlStaff").empty();
                //$("#ddlStaff").append("<option value='-1'>Select</option>");
                $("#ddlStaff").append("<option value='0'>YYY</option>");
                $.each(JSON.parse(msg.d), function (index, obj) {
                    $("#ddlStaff").append("<option value='" + obj.Staff_Id + "'>" + obj.Staff_Id + "</option>");
                });
            },
            error: function (msg) {
                jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
                });
            }
        });
    }
    function GetPostList() {
        $.ajax({
            type: "POST",
            url: "CreateUser.aspx/GetGroups",
            data: "{}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg != null && msg != "") {
                    if (msg.d != null && msg.d != "") {
                        if (msg.d.length > 0) {
                            $('#ddlPost').get(0).options.length = 0;
                            $('#ddlPost').get(0).options[0] = new Option("YYY", "0");
                            $.each(msg.d, function (index, item) {
                                $('#ddlPost').get(0).options[$('#ddlPost').get(0).options.length] = new Option(item.GroupName, item.GroupId);

                            });
                        }
                    }
                }
            },
            error: function (msg) {
                jAlert('Group cannot be added. Try again.', 'Alert!', function (r) {
                });
            }
        });
    }

    function Clear() {
        $('#ddlmonth').get(0).selectedIndex = 0;
        $('#ddlPost').get(0).selectedIndex = 0;
        $('#ddlStaff').get(0).selectedIndex = 0;
    }


    function getAttendanceRecord() {
        var radioval = 0;
        debugger;
        if ($("#rbtAddition").is(":checked")) {
            radioval = 1;
        }
        else {
            radioval = 2;
        }

        $.ajax({
            type: "POST",
            dataType: "json",
            data: "{Radioval:'" + radioval + "',month:'" + $('#ddlmonth option:selected').val() + "',post:'" + $('#ddlPost option:selected').text() + "',Eid:'" + $('#ddlStaff option:selected').text() + "'}",
            url: "SalaryPayableReport.aspx/GetAttendanceRecord",
            contentType: "application/json;charset=utf-8",
            success: function (msg) {
                deleteRow('tblApplied');
                if (msg.d.length > 0) {
                    addTableRow1('#tblApplied', msg);
                    $("#btnDisplay").attr('disabled', null);
                }
                else {
                    jAlert('Record Not Found', 'Information Message', function (r) {
                    });
                }
            },
            error: function (msg) {
            }
        });
    }    
    function addTableRow1(jQtable, msg) {
        //deleteRow('tblApplied');
        debugger;
        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);

        for (var z = 0; z < msg.d.length; z++) {
            var count = table.rows.length;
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
                    debugger;
                    switch (i) {
                        case 0:
                            tds += "<td  style='width:5%;'align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            debugger;
                            tds += "<td  id='Td1' style='width:5%;'align='left' >";
                            tds +=  msg.d[z].Applicant ;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td id='Td2' style='width:20%;'align='left'>";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            tds += "<td id='Td8' style='width:10%;'align='center' >";
                            tds += msg.d[z].Destination;
                            tds += "</td>";
                            tds += "<td id='Td8' style='width:8%;'align='center' >";                            
                            tds += msg.d[z].state;
                            tds += "</td>";
                           
                            
                            break;
                        case 3:
                            tds += "<td  type='text' style='width:7%;'align='center' >";                            
                            tds += msg.d[z].SGPA3;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td   id='Td4'  style='width:7%;'align='center' >";                            
                            tds += msg.d[z].MotherOccupation;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td   id='Td5' style='width:7%;'align='center' >";                            
                            tds += msg.d[z].MotherName;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td  style='width:7%;'align='center' >";                           
                            tds += msg.d[z].StudentCode;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td  style='width:7%;'align='center' >";
                            tds +=msg.d[z].FatherName;
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td   id='Td6' style='width:7%;'align='center' >";                            
                            tds +=msg.d[z].AccountNo;
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td id='Td7'  style='width:7%;'align='center' >";                            
                            tds +=msg.d[z].Sector_Name;
                            tds += "</td>";
                            break;
                        case 10:
                            tds += "<td   id='Td9' style='width:8%;'align='center'>";                           
                            tds +=msg.d[z].Total_Workbook;
                            tds += "</td>";
                            break;
                        case 11:
                            tds += "<td  style='width:8%;'align='center'>";                            
                            tds += msg.d[z].page;
                            tds += "</td>";
                            break;


                        case 12:
                            tds += "<td  id='Td10'  style='width:12%;'align='center'>";                            
                            tds += msg.d[z].Paper1;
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
    function deleteRow(tableID) {
        debugger;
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


    //function rahulvsnahipta(count) {
    //    debugger;

    //    var moti = parseFloat($('#txtTotald')[0].value) - parseFloat($("#motipresentday_" + count + "")[0].value) - parseFloat($('#txtleavebalance ')[0].value) - parseFloat($('#txtlet')[0].value);
    //   // var moti = parseFloat($('#txtTotald')[0].value) -  count ;
        
    //    $("#txtSGPA3_" + count + "")[0].value = moti;       
    //}
    

    function rahulv() {
        debugger;
        var moti1 = parseFloat($('#txtTotald')[0].value) / parseFloat($('#txtstate')[0].value) * parseFloat($('#txtSGPA3')[0].value);

        $('#txtGrandPaid')[0].value = moti1;
     


    }
    function displayFile() {
        debugger;
        $.ajax({
            type: "POST",
            dataType: "json",
            data: "{Month:'" + $('#ddlmonth option:selected').text() + "',post:'" + $('#ddlPost option:selected').text() + "',Eid:'" + $('#ddlStaff option:selected').text() + "',Date:'" + $('#txtdate')[0].value + "'}",
            url: "SalaryPayableReport.aspx/CreatePayble",
            contentType: "application/json;charset=utf-8",

            success: function (msg) {
                window.open('../reports/ReportViewer.aspx?FileName=StaffPaybleReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                $('#wait').hide();              
            },
            error: function (msg) {
            }
        });
    }
    function OnRadioClick(ratio) {
        debugger;        
        if (ratio.value == "1") {
            window.location.reload();
        }
        else if (ratio.value == "2") {           
        }
    }
</script>

<%--===============================================================HTML=============================================================================--%>

 <input type="hidden" value="HR" class="pageHead" />  
              <div class="header" style="background-color: #D6E5F5; color: #050D14;padding-left:0px;display:none;">
             <center>
        <input type="radio" value="1" id="rbtAddition"  class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;ADD&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtUpdation" class="inputRadio" checked="checked" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;UPDATE
                </center>  </div>
        <%-- </td>
      </tr>
   </table>--%>
   

   <table style="width: 70%;" class="data-table" id="table1" align="center"
      border="0">
      <tr id="monthrow">
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 50px;" id="txtdate"
                    placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="changedate(this)" />
            </td>
<td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Month
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddlmonth" style="width: 200px" >
                    <option value="1" selected>January</option>
                    <option value="2">February</option>
                    <option value="3">March</option>
                    <option value="4">April</option>
                    <option value="5">May</option>
                    <option value="6">June</option>
                    <option value="7">July</option>
                    <option value="8">August</option>
                    <option value="9">September</option>
                    <option value="10">October</option>
                    <option value="11">November</option>
                    <option value="12">December</option>
                </select>
            </td>
        </tr>

        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                Group
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td style="width: 200px;">
                <select id="ddlPost" class="form-control input-sm" style="width: 200px;">
                    <option>YYY</option>
                </select>
            </td>
              <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
               Staff Id
            </td>
            <td style="width: 200px;">
                <select id="ddlStaff" class="form-control input-sm" style="width: 200px;">
                <option>YYY</option>
                </select>
            </td>
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                  <input type="button" class="btn btn-primary" id="btnSubmit" value="Submit" onclick="getAttendanceRecord()" />
                  <input type="button" class="btn btn-success" id="btnDisplay" value="DisplayFile" onclick="displayFile()"/>              
                 <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location = '../Home/HomPg.aspx'" />                   
            </td>
        </tr>
    </table>
   
  

    <table style="width: 100%;" class="data-table" id="tblApplied" align="center"
        border="0">
        <tr>
            <td>SR. No
            </td>
            <td>Staff ID
            </td>
            <td align="left">Staff Name
            </td>
            <td align="left">Designation
            </td>
             <td align="center">Gross Salary
            </td>
            <td>Total Day
            </td>
            <td>Present
            </td>
            <td>Absent
            </td>
            <td>HD/LATE
            </td>
            <td>Leave Balance
            </td>
            <td>Granted
            </td>
            <td>Total Pay Day
            </td>
           
            <td>Debit </td>
            <td>PT </td>
            <td>Net Payble</td>
        </tr>
    </table>

</asp:Content>


