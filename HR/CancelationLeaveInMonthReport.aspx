<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="CancelationLeaveInMonthReport.aspx.cs" Inherits="HR_CancelationLeaveInMonthReport" %>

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
        debugger;
        getStaffDataLoad();
        //For Calendar Control
        $("#startDate").datepicker({
            dateFormat: "dd/mm/yy",
        });

        $("#endDate").datepicker({
            dateFormat: "dd/mm/yy"
        });

        $('#startDate')[0].value = fngetDate();
        $("#startDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

        $('#endDate')[0].value = fngetDate();
        $("#endDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

        GetPostList();
        GetDepartment();

        $('#txtName').bind('keyup', function (e) {
            fnStaffDetails($('#txtName'));
        });        
        

    });

    function GetPostList() {

        $.ajax({
            type: "POST",
            data: "{}",
            //url: "Interview.aspx/GetDepartment",
            url: "OfferLetter.aspx/GetPostList",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $("#ddlPost").append("<option value='YYY'>YYY</option>");
                $.each(JSON.parse(msg.d), function (index, obj) {
                    // $("#ddlPost").append("<option value='" + obj.GroupName + "'>" + obj.GroupName + "</option>");                    
                    $("#ddlPost").append("<option value='" + obj.Post + "'>" + obj.Post + "</option>");
                });
            },
            error: function (msg) {
                jAlert('Post cannot be added. Try again.', 'Alert!', function (r) {
                });
            }
        });
    }

    function GetDepartment() {
        $.ajax({
            type: "POST",
            data: "{}",
            url: "Interview.aspx/GetDepartment",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $("#ddlDept").append("<option value='YYY'>YYY</option>");
                $.each(JSON.parse(msg.d), function (index, obj) {
                    $("#ddlDept").append("<option value='" + obj.GroupName + "'>" + obj.GroupName + "</option>");
                });
            },
            error: function (msg) {
                jAlert('Post cannot be added. Try again.', 'Alert!', function (r) {
                });
            }
        });
    }

    function fnStaffDetails(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "StaffConfirmationLetter.aspx/GetStaffName",
                data: "{Name:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {

                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#StaffID')[0].value = LTrim(RTrim(loc_array[7]));
                            $('#txtName')[0].value = LTrim(RTrim(loc_array[0]));
                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }

    function getStaffDataLoad() {
        deleteRow("autoTable");
        $.ajax({
            type: "POST",
            data: "{}",
            url: "CancelationLeaveInMonthReport.aspx/GetStaffListLoad",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d.length > 0) {
                    addTableRow($('#autoTable'), msg);
                    $('#btnDisplay').attr('disabled', null);
                }
                else {
                    jAlert('Record not found', 'Information Message', function (r) {
                    });
                }
            },
            error: function (msg) {
                jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
                });
            }
        });
    }
    function getStaffData() {
    deleteRow("autoTable");
        $.ajax({
            type: "POST",
            data: "{StartDate:'" + $("#startDate")[0].value + "',EndDate:'" + $("#endDate")[0].value + "',Department:'" + $("#ddlDept option:selected").val() + "',Post:'" + $("#ddlPost option:selected").val() + "',StaffID:'"+$("#StaffID")[0].value+"',Leave:'"+$("#ddlLeave option:selected").val()+"'}",
            url: "CancelationLeaveInMonthReport.aspx/GetStaffList",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                 if (msg.d.length > 0) {
                     addTableRow($('#autoTable'), msg);
                     $('#btnDisplay').attr('disabled', null);
                  }
                  else {
                      jAlert('Record not found', 'Information Message', function (r) {
                      });
                  }
            },
            error: function (msg) {
                jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
                });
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

      function addTableRow(jQtable, msg) {
          debugger;
          jQtable.each(function () {
              var $table = $(this);
              var n = $('tr:last td', this).length + 1;
              var srno = 1;
              for (var z = 0; z < msg.d.length; z++) {
                  var tds;
                  if (((z + 1) % 2) === 0)
                      tds = "<tr class='odd'>";
                  else
                      tds = "<tr class='even'>";
                  for (var i = 0; i < n; i++) {
                      switch (i) {
                          case 0:
                              tds += "<td style='width:5%;'align='center' >";
                              tds += srno;
                              tds += "</td>";
                              srno++;
                              break;
                          case 1:
                              tds += "<td style='width:5%;'align='center' >";
                              tds += msg.d[z].Date;
                              tds += "</td>";
                              tds += "<td style='width:6%;'align='center' >";
                              tds += msg.d[z].StudentCode;
                              tds += "</td>";
                              break;
                          case 2:
                              tds += "<td style='width:25%;'align='left' >";
                              tds += msg.d[z].Name;
                              tds += "</td>";
                              break;
                          case 3:
                              tds += "<td style='width:10%;'align='center' >";
                              tds += msg.d[z].GroupName;
                              tds += "</td>";
                              break;
                          case 4:
                              tds += "<td style='width:10%;display:none;'align='center' >";
                              tds += msg.d[z].GroupMemberName;
                              tds += "</td>";
                              break;
                          case 5:
                              tds += "<td style='width:10%;'align='center' >";
                              tds += msg.d[z].Subject;
                              tds += "</td>";
                              break;
                          case 6:
                              tds += "<td style='width:10%;'align='center' >";
                              tds += msg.d[z].subject3;
                              tds += "</td>";
                              tds += "<td style='width:10%;'align='center' >";
                              tds += msg.d[z].subject4;
                              tds += "</td>";
                              tds += "<td style='width:10%;'align='center' >";
                              tds += msg.d[z].subject5;
                              tds += "</td>";
                              tds += "<td style='width:10%;'align='center' >";
                              tds += msg.d[z].subject6;
                              tds += "</td>";
                              break;                         
                      }
                  }
                  tds += '</tr>';

                  if ($('tbody', this).length > 0)
                      $('tbody', this).append(tds);
                  else
                      $(this).append(tds);
              }
          });
      }

      function DisplayFile(){
      $.ajax({
            type: "POST",
            data: "{StartDate:'" + $("#startDate")[0].value + "',EndDate:'" + $("#endDate")[0].value + "'}",
            url: "CancelationLeaveInMonthReport.aspx/ViewFile",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                window.open('../reports/ReportViewer.aspx?FileName=CancelationLeaveInMonthReport.html&Form=HTML', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
            },
            error:function(msg){
             jAlert('Record Not Found', 'Message', function (r) {
                });
                return;
            }
        });
      }

</script>

<%--=================================================================HTML================================================================================--%>

<input type="hidden" id="StaffID" value='YYY' />


   
    <table style="width: 70%;" class="data-table" id="table1" align="center" border="0">
        <tr>
            <td>
                From
            </td>
            <td>
                <input type='text' id='startDate' class="form-control input-sm" style="width: 100px;" />
            </td>
            <td>
                Till
            </td>
            <td>
                <input type='text' id='endDate' class="form-control input-sm" style="width: 100px;" />
            </td>
        </tr>
        <tr style="display:none;">
            <td>
                Department
            </td>
            <td>
                <select id="ddlDept" class="form-control input-sm" style="width: 225px;">
                </select>
            </td>
            <td>
                Designation
            </td>
            <td>
                <select id="ddlPost" class="form-control input-sm" style="width: 225px;">
                </select>
            </td>
        </tr>
        <tr style="display:none;">
            <td>
                Staff Name
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 225px;" id="txtName" value='YYY'/>
            </td>
            <td>
                Leave Type
            </td>
            <td>
                <select id="ddlLeave" class="form-control input-sm" style="width: 225px;">
                <option value="YYY">YYY</option>
                <option value="EL">EL</option>
                <option value="CL">CL</option>
                <option value="ML">ML</option>
                <option value="SL">SL</option>
                <option value="DL">DL</option>
                <option value="OL">OL</option>
                </select>
            </td>
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                <%--<input type="button" class="btn btn-success btn-sm" id="btnSubmit" value="SUBMIT" onclick="getStaffData();"/>
                <input type="button" class="btn btn-warning btn-sm" id="btnDisplay" value="DISPLAY FILE" onclick="DisplayFile();"/>
                <input type="button" class="btn btn-primary btn-sm" id="btnclear" value="CLEAR"  onclick="window.location.reload();" />
                <input type="button" class="btn btn-danger btn-sm" id="btnexit" value="EXIT"  onclick="window.location='../Home/HomPg.aspx'" />--%>

                 <input type="button" class="btn btn-primary" id="btnSubmit" value="SUBMIT" onclick="getStaffData();" />
                <input type="button" class="btn btn-success" id="btnDisplay" disabled="disabled" value="DISPLAY FILE" onclick="DisplayFile();"/>
                <input type="button" class="btn btn-warning" id="btnclear" value="CLEAR" onclick="window.location.reload();" />
                <input type="button" class="btn btn-danger" id="btnexit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>

   <table style="width: 100%;" class="table table-bordered" id="autoTable" align="center" border="0">
   <tr style='color:blue;font-weight:bold;text-align:center;'>
        <td>Sr. No</td>
         <td>Date</td>
        <td>Staff ID</td>
        <td align="left">Staff Name</td>
        <td style="display:none;">Department</td>
        <td>Designation</td>
        <td>Leave Type</td>
        <td>Applied Reason</td> 
        <td>Rejected On</td> 
        <td>Rejected By</td> 
        <td>Rejected Reason</td> 
   </tr>
   </table>

</asp:Content>

