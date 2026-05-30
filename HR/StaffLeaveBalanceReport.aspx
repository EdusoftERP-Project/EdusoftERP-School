<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StaffLeaveBalanceReport.aspx.cs" Inherits="HR_StaffLeaveBalanceReport" %>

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
    //function GetPostList() {
    //    $.ajax({
    //        type: "POST",
    //        data: "{}",
    //        url: "OfferLetter.aspx/GetPostList",
    //        contentType: "application/json;charset=utf-8",
    //        dataType: "json",
    //        success: function (msg) {
    //            $("#ddlPost").empty();
    //            $("#ddlPost").append("<option value='-1'>Select</option>");
    //            $("#ddlPost").append("<option value='0'>YYY</option>");
    //            $.each(JSON.parse(msg.d), function (index, obj) {
    //                $("#ddlPost").append("<option value='" + obj.Id + "'>" + obj.Post + "</option>");
    //            });
    //        },
    //        error: function (msg) {
    //            jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
    //            });
    //        }
    //    });
    //}


    function Clear() {
        $('#ddlmonth').get(0).selectedIndex = 0;
        $('#ddlPost').get(0).selectedIndex = 0;
        $('#ddlStaff').get(0).selectedIndex = 0;
    }


    function getBalanceLeave() {
        $.ajax({
            type: "POST",
            dataType: "json",
            data: "{post:'" + $('#ddlPost option:selected').text() + "',Eid:'" + $('#ddlStaff option:selected').text() + "'}",
            url: "StaffLeaveBalanceReport.aspx/GetBalanceLeave",
            contentType: "application/json;charset=utf-8",
            success: function (msg) {
                deleteRow('tblApplied');
                if (msg.d.length > 0) {
                    $('#btnDisplay').prop("disabled", false);
                    addTableRow('#tblApplied', msg)
                }
                else {
                    jAlert('Record Not Found', 'Information Message', function (r) {
                    });
                }
            },
            error: function (msg) {
                jAlert('something went wrong please try again after sometime', 'Alert!', function (r) {
                });
            }
        });
    }

    function addTableRow(jQtable, msg) {
        deleteRow('tblApplied');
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
                            tds += "<td style='width:3%;'align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:3%;'align='center' >";
                            tds += msg.d[z].subject7;
                            tds += "</td>";
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:10%;'align='left' >";
                            tds += msg.d[z].FatherName;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:3%;'align='center' >";
                            tds += msg.d[z].subject1;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:3%;'align='center' >";
                            tds += msg.d[z].subject2;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:3%;'align='center' >";
                            tds += msg.d[z].subject3;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:3%;'align='center' >";
                            tds += msg.d[z].subject4;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:3%;'align='center' >";
                            tds += msg.d[z].subject5;
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='width:3%;'align='center' >";
                            tds += msg.d[z].subject6;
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

    function displayFile() {
        window.open('../reports/ReportViewer.aspx?FileName=StaffLeaveBalanceReport.html&Form=HTML', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
    }

</script>

<%--===============================================================HTML=============================================================================--%>

 <input type="hidden" value="HR" class="pageHead" />
   <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Staff Leave Balance Report</span>--%>
   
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
               Staff ID
            </td>
            <td style="width: 200px;">
                <select id="ddlStaff" class="form-control input-sm" style="width: 200px;">
                <option>YYY</option>
                </select>
            </td>
        </tr>

        <tr style="display:none;">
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
             
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                  <input type="button" class="btn btn-primary" id="btnSubmit" value="Submit" onclick="getBalanceLeave()" />
                  <input type="button" class="btn btn-success" id="btnDisplay" value="DisplayFile" onclick="displayFile()" disabled="disabled"/>
                  <input type="button" class="btn btn-primary" id="btnclear" value="CLEAR" onclick="location.reload()" />
                  <input type="button" class="btn btn-primary" id="btnexit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
   
  

   <table style="width: 100%;" class="data-table" id="tblApplied" align="center"
      border="0">
      <tr>
      <td>
      Sr. No
      </td>
           <td>
      Staff ID
      </td>
      <td align='left'>
      Staff Name
      </td>
      <td align='left'>
      Designation
      </td>
      <td align='center'>
      PL
      </td>
      <td align='center'>
      CL
      </td>
      <td align='center'>
     SL
      </td>     
      <td align='center'>
      ML
      </td>
      <td align='center'>
      OL
      </td>
      <td align='center'>
      Total Balance
      </td>
      </tr>
  </table>

</asp:Content>


