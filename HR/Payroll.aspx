<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" 
CodeFile="Payroll.aspx.cs" Inherits="HR_Payroll" %>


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
  <%--  <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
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

<%--===================================================================JavaScript=============================================================--%>

    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            $('#txtdate')[0].value = fngetDate();
            $('#txtdate').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });

        
            GetStaffList();
            GetPostList();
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
                  
                    //For PaySlip
                    $("#ddlStaff").empty();
                    $("#ddlStaff").append("<option value='-1'>Select</option>");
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
                data: "{}",
                url: "OfferLetter.aspx/GetPostList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    
                    //For PayRoll
                    $("#ddlPost").empty();
                    $("#ddlPost").append("<option value='-1'>Select</option>");
                    $("#ddlPost").append("<option value='0'>YYY</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlPost").append("<option value='" + obj.Id + "'>" + obj.Post + "</option>");
                    });   
                },
                error: function (msg) {
                    jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }

        function checkHead(Control) {
            var val = Control.value;
            if (val == 1) {
                window.location = '../HR/Payroll.aspx'
            }
            else if (val == 2) {
                window.location = '../HR/Payslip.aspx'
            }
        }

        function getData() {
            $.ajax({
                type: "POST",
                data: "{Month:'" + $('#ddlMonth option:selected').val() + "',post:'" + $('#ddlPost option:selected').text() + "',Date:'" + $('#txtdate')[0].value + "'}",
                url: "Payroll.aspx/GetStaff",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;
                        addTableRow('#tablePayroll', msg);
                    }
                    else {
                        jAlert('Record Not Found', 'Error Message', function (r) {
                        });
                    }

                },
                error: function (msg) {
                }
            });
         
        }


        function addTableRow(jQtable, msg) {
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
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Applicant;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='center' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='center' >";
                                tds += msg.d[z].FatherName;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10%;'align='center' >";
                                tds += msg.d[z].ContactNo;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10%;'align='center' >";
                                tds += msg.d[z].MotherOccupation;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:10%;'align='center' >";
                                tds += msg.d[z].MotherName;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:10%;'align='center' >";
                                tds += msg.d[z].AccountNo;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:10%;'align='center' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:10%;'align='center' >";
                                tds += msg.d[z].FatherMail;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:10%;'align='center' >";
                                tds += msg.d[z].MotherMail;
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:10%;'align='center' >";
                                tds += msg.d[z].SelfMail;
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:10%;'align='center' >";
                                tds += "<input type='text' class='form-control input-sm' />";
                                tds += "</td>";
                                break;
                            case 13:
                                tds += "<td style='width:10%;'align='center' >";
                                tds += msg.d[z].SelfMail;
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


         </script>
    

<%--===================================================================HTML=============================================================--%>
  <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> PayRoll </span>--%>
   <table style="width: 70%;" class="data-table" id="table1" align="center"
      border="0">
      <tr>
            <td colspan="4" align="center" >
            <input type="radio" value="1" id="rbtSalary" checked="checked" class="inputRadio" onclick='checkHead(this)'
               name="ChkNewHead" />
            Salary Calculate &nbsp;&nbsp;&nbsp;
            <input type="radio" value="2" id="rbtPayslip" class="inputRadio" name="ChkNewHead" onclick='checkHead(this)'/>Payslip
         </td>
      </tr>
   </table>
<%--===================================================================Salary CALCULATE=============================================================--%>
   <table style="width: 70%;" class="data-table" id="tableSalaryCalculate" align="center"
      border="0">

      <tr>
            <td colspan="4" align="center" >
            <input type="radio" value="1" id="Radio1" checked="checked" class="inputRadio"
               name="Chknewupdate" />
            Addition &nbsp;&nbsp;&nbsp;
            <input type="radio" value="2" id="Radio2" class="inputRadio" name="Chknewupdate" />Updation
         </td>
      </tr>
    <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 200px;" id="txtdate"
                    placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="changedate(this)"/>
            </td>
              <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Month
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddlMonth" style="width: 200px;">
                        <option value="1">January</option>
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
                Post
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td style="width: 200px;">
                <select id="ddlPost" class="form-control input-sm" style="width: 200px;">
                    <option>YYY</option>
                </select>
            </td>
            <td colspan='2'></td>
          </tr>
         <tr>
         <td colspan="4" style="text-align: center;">
            <input type="button" class="btn btn-primary" id="btnSubmit" value="SUBMIT" onclick='getData();'/>
            <input type="button" class="btn btn-primary" id="btnDisplay" value="DISPLAY" />
            <input type="button" class="btn btn-primary" id="btnClear" value="CLEAR" onclick="Clear()" />
            <input type="button" class="btn btn-primary" id="btnExit" value="EXIT" onclick="window.location='../Menus/HRMenu.aspx'" />
         </td>
      </tr>
      </table>
       
       <table id="tablePayroll" class="table table-condensed" style="width: 100%;">
        <thead>
            <tr>
                <td style="width: 5%;">
                    Sr.No
                </td>
                <td style="width: 5%;">
                    Staff ID
                </td>
                <td style="width: 20%;">
                    Employee Name
                </td>
                <td style="width: 5%;">
                    Post
                </td>
                <td style="width: 5%;">
                    Total<br.> Days
                </td>
                <td style="width: 5%;">
                    Present Days
                </td>
                <td style="width: 5%;">
                    Absent Days
                </td>
                <td style="width: 5%;">
                    Granted Days
                </td>
                <td style="width: 5%;">
                    Payble Days
                </td>
                <td style="width: 5%;">
                    Gross Salary
                </td>
                <td style="width: 5%;">
                    Total Less
                </td>
                <td style="width: 5%;">
                    Payble 
                </td>
                <td style="width: 10%;">
                    Other deduct
                </td>
                <td style="width: 5%;">
                    Net Payble
                </td>
              </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
     
     
</asp:Content>


