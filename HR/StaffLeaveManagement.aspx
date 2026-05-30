<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StaffLeaveManagement.aspx.cs" Inherits="HR_StaffLeaveManagement" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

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


        //For Calendar Control
        $("#startDate").datepicker({
            dateFormat: "dd/mm/yy"
        });

        $("#endDate").datepicker({
            dateFormat: "dd/mm/yy"
        });

        $('#startDate')[0].value = fngetDate();
        $("#startDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

        $('#endDate')[0].value = fngetDate();
        $("#endDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });


        getdetails();
        $('#tblAction').hide();

        $("#ApproveFrom").datepicker({
            dateFormat: "dd/mm/yy"
        });

        $("#ApproveTill").datepicker({
            dateFormat: "dd/mm/yy"
        });


//        $('#ApproveFrom')[0].value = fngetDate();
//        $('#ApproveFrom').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });

//        $('#ApproveTill')[0].value = fngetDate();
//        $('#ApproveTill').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });

    });


    function chechChange() {
        debugger;
        getdetails();
    }

    function getdetails() {
        debugger;
        var radioval = 0;
        if ($("#rbtAddition").is(":checked")) {
            radioval = 1;
        }
        else if ($("#rbtUpdation").is(":checked")) {
            radioval = 2;
        }

        $.ajax({
            type: "POST",
            dataType: "json",
            contentType: "application/json;charset=utf-8",
            data: "{Radioval:'" + radioval + "'}",
            url: "StaffLeaveManagement.aspx/GetData",
            success: function (msg) {
                deleteRow('tblApplied');
                if (msg.d.length > 0) {
                    addTableRow('#tblApplied', msg);
                }
                else {
                    jAlert('Record Not Found', 'Message', function (r) {
                    });
                    return;
                }
            },
            error: function (msg) {
                jAlert('Record Not Found', 'Error Message', function (r) {
                });
                return;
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
                            tds += "<td style='width:5%;'align='center'>";
                            tds += count;
                            tds += "</td>";
                            tds += "<td style='width:7%;'align='center' >";
                            tds += msg.d[z].CreatedDate;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:6%;'align='center' >";
                            tds += msg.d[z].StudentCode;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:7%;'align='center' >";
                            tds += msg.d[z].MotherName;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:8%;'align='center' >";
                            tds += msg.d[z].Date;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:6%;'align='center' >";
                            tds += msg.d[z].Datenew;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:10%;display:none;'align='center' >";
                            tds += msg.d[z].FatherMail;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:15%;'align='left' >";
                            tds += msg.d[z].MotherMail;
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='width:6%;'align='center' >";
                            tds += msg.d[z].FatherName;
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td style='width:5%;'align='center' >";
                            if (msg.d[z].FatherName == "Applied" || msg.d[z].FatherName == "Canceled") {
                                // tds += "<input type='submit' value='Grant' id='Grant_" + msg.d[z].Applicant + "' class='btn btn-primary' onclick='UpdateData(this);'>";
                                tds += "<a href='#' onclick='UpdateData(this);' id='Grant_" + msg.d[z].Applicant + "' class='btn btn-primary'><b>ACTION</b></a>"
                            }
                            else {
                                //tds += "<input type='submit' value='Revoke' id='Revoke_" + msg.d[z].Applicant + "' class='btn btn-primary' onclick='UpdateData(this);'>";
                                tds += "<a href='#' onclick='UpdateData(this);' id='Revoke_" + msg.d[z].Applicant + "' class='btn btn-primary'><b>DECLINE</b></a>"
                            }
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


    function UpdateData(control) {
        debugger;
        $('#table1').hide();
        $('#tblApplied').hide();
        getAppliedData(control);
        //getAdjusting(control);
        $('#tblAction').show();
    }

    function getAppliedData(control) {
        //alert(control.id);
        debugger;
        var string = control.id;
        var string1 = string.split('_');
        if (string1[0] == 'Revoke') {
            $('#UpdateGrant').prop("disabled", true);
            $('#ApproveFrom').prop("disabled", true);
            $('#ApproveTill').prop("disabled", true);
        }

        $.ajax({
            type: "POST",
            dataType: "json",
            data: "{Type:'" + string1[0] + "',ID:'" + string1[1] + "'}",
            url: "StaffLeaveManagement.aspx/getAppliedData",
            contentType: "application/json;charset=utf-8",
            success: function (msg) {
                debugger;
                $("#ELPL").val(JSON.parse(msg.d)[0].EL);
                $("#CL").val(JSON.parse(msg.d)[0].CL);
                $("#MLSL").val(JSON.parse(msg.d)[0].ML);
                $("#SL").val(JSON.parse(msg.d)[0].SL);
                $("#DL").val(JSON.parse(msg.d)[0].DL);
                $("#OL").val(JSON.parse(msg.d)[0].OL);
                $("#TotalLeave").val(JSON.parse(msg.d)[0].TotalLeave);

                $("#BalELPL").val(JSON.parse(msg.d)[0].BalEL);
                $("#BalCL").val(JSON.parse(msg.d)[0].BalCL);
                $("#BalMLSL").val(JSON.parse(msg.d)[0].BalML);
                $("#BalSL").val(JSON.parse(msg.d)[0].BalSL);
                $("#BalDL").val(JSON.parse(msg.d)[0].BalDL);
                $("#BalOL").val(JSON.parse(msg.d)[0].BalOL);
                $("#BalTotalLeave").val(JSON.parse(msg.d)[0].BalTotalLeave);

                $("#txtName").html(JSON.parse(msg.d)[0].Name);
                $("#txtType").html(JSON.parse(msg.d)[0].LeaveType);

                //                if (JSON.parse(msg.d)[0].LeaveType.toString() == 'MLSL') {
                //                    debugger;
                //                    $("#txtType").html('ML');
                //                }
                //                else if (JSON.parse(msg.d)[0].LeaveType.toString() == 'ELPL') {
                //                    debugger;
                //                    $("#txtType").html('EL');
                //                }
                //                else {
                //                    $("#txtType").html(JSON.parse(msg.d)[0].LeaveType);
                //                }


                $("#AppliedFrom").val(JSON.parse(msg.d)[0].LeaveFrom);
                $("#AppliedTill").val(JSON.parse(msg.d)[0].LeaveTill);
                $("#applieddays").html(JSON.parse(msg.d)[0].Days);
                $("#MssgStaff").val(JSON.parse(msg.d)[0].Message);

                //HOD 
                if (JSON.parse(msg.d)[0].HODStatus == "PENDING") {
                    $("#ApproveFrom").val(JSON.parse(msg.d)[0].LeaveFrom);
                    $("#ApproveTill").val(JSON.parse(msg.d)[0].LeaveTill);
                }
                else if (JSON.parse(msg.d)[0].ApprovedFrom == "--") {
                    $("#ApproveFrom").val(JSON.parse(msg.d)[0].ApprovedFrom);
                    $("#ApproveTill").val(JSON.parse(msg.d)[0].ApprovedTill);
                }
                else {
                    $("#ApproveFrom").val(JSON.parse(msg.d)[0].ApprovedFrom);
                    $("#ApproveTill").val(JSON.parse(msg.d)[0].ApprovedTill);
                }
                $("#MssgHOD").val(JSON.parse(msg.d)[0].MessageHOD);
                $("#lblHODStatus").html(JSON.parse(msg.d)[0].HODStatus);
                $("#lblHODTime").html(JSON.parse(msg.d)[0].LabelHOD);

                $("#RequestID").val(JSON.parse(msg.d)[0].RequestID);
                $("#StaffID").val(JSON.parse(msg.d)[0].StaffID);
            },
            error: function (msg) {
                jAlert('Error Occured.Please try again', 'Error Message', function (r) {
                });
                return;
            }
        });
    }


    function getAdjusting(control) {
        //alert(control.id);
        debugger;
        var string1 = control.id.split('_');
       // var string1 = string.split('_');
        $.ajax({
            type: "POST",
            dataType: "json",
            data: "{Type:'" + string1[0] + "',ID:'" + string1[1] + "'}",
            url: "StaffLeaveManagement.aspx/getAdjusting",
            contentType: "application/json;charset=utf-8",
            success: function (msg) {
                debugger;
                if (msg.d != "[]") {
                    $("#txtAdjust").html(JSON.parse(msg.d)[0].Name);
                    $("#txtadjuststatus").html(JSON.parse(msg.d)[0].AdjustmentStatus);
                    if ((msg.d)[0].AdjustmentStatus == "Rejected") {
                        $("#txtadjuststatus").css('color', 'red');
                    }
                    else if ((msg.d)[0].AdjustmentStatus == "Accepted") {
                        $("#txtadjuststatus").css('color', 'green');
                    }
                }
                else {
                    $("#txtAdjust").html('- -');
                    $("#txtadjuststatus").html('- -');
                    $("#txtadjuststatus").css('color', 'red');
                }
            },
            error: function (msg) {
                jAlert('Error Occured.Please try again', 'Error Message', function (r) {
                });
                return;
            }
        });
    }



    function EditUpdateData(control) {
        debugger;
        // alert(control.id);

        var from = $('#ApproveFrom').val().split("/");
        var f = new Date(from[2], from[1] - 1, from[0]);

        var till = $('#ApproveTill').val().split("/");
        var t = new Date(till[2], till[1] - 1, till[0]);

        var tp = t - f;
        var diffDays = Math.ceil(tp / (1000 * 3600 * 24));
        diffDays = diffDays + 1;

        if ($('#MssgHOD').val() == "") {
            jAlert('Please Enter Your Message', 'Message', function (r) {
                return false;
            });
        }
        else if ($('#ApproveFrom').val() == "") {
            jAlert('Please Enter Approval From Date', 'Message', function (r) {
                return false;
            });
        }
        else if ($('#ApproveTill').val() == "") {
            jAlert('Please Enter Approval Till Date', 'Message', function (r) {
                return false;
            });
        }
        else if (f>t) {
            jAlert('Please Check the Date', 'Message', function (r) {
                return false;
            });
        }
        else {
            var type = control.id;
            $.ajax({
                type: "POST",
                dataType: "json",
                data: "{Type:'" + type + "',ApproveFrom:'" + $("#ApproveFrom").val() + "',ApproveTill:'" + $("#ApproveTill").val() + "',Message:'" + $("#MssgHOD").val() + "',ReqID:'" + $("#RequestID").val() + "',ApproveDays:'" + diffDays + "'}",
                url: "StaffLeaveManagement.aspx/UpdateData",
                contentType: "application/json;charset=utf-8",
                success: function (msg) {

                    if (msg.d == "-10") {
                        jAlert('Error Occured.Contact Administrator', 'Error Message', function (r) {
                            window.location.reload();
                        });
                    }
                    else if (msg.d == "-100") {
                        jAlert('Error Occured.Please try Again', 'Error Message', function (r) {
                            window.location.reload();
                        });
                    }
                    else if (msg.d == "100") {
                        jAlert('Leave Processed SuccessFully', 'Success Message', function (r) {
                            window.location.reload();
                            return false;
                        });
                    }
                    else if (msg.d == "200") {
                        jAlert('Leave Request has been Canceled', 'Success Message', function (r) {
                            window.location.reload();
                        });
                        return;
                    }
                    else if (msg.d == "-200") {
                        jAlert('Error Occured.Please try Again', 'Error Message', function (r) {
                            window.location.reload();
                        });
                    }
                    else {
                        jAlert('Error Occured.Please try again', 'Error Message', function (r) {
                            window.location.reload();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Occured.Please try again', 'Error Message', function (r) {
                        window.location.reload();
                    });
                    return;
                }
            });
        }
    }

    function ConfirmRevokeLeave(control) {
        jConfirm('Are you sure you want to cancel this request?', 'Confirm Action', function (r) {
            if (r) {
                $('#UpdateGrant').prop("disabled", true);
                EditUpdateData(control);
            }
        });
    }

    function RevokeLeave(control) {
        debugger;
        var string = control.id;
        var string1 = string.split('_');
      
     $.ajax({
         type: "POST",
         dataType: "json",
         data: "{Type:'" + string1[0] + "',ReqID:'" + string1[1] + "'}",
         url: "StaffLeaveManagement.aspx/RevokeLeave",
         contentType: "application/json;charset=utf-8",
         success: function (msg) {
         },
         error:function(msg) {
         }
     });
 }


 function getdetailsDateWise() {
     var radioval = 0;
     if ($("#rbtAddition").is(":checked")) {
         radioval = 1;
     }
     else if ($("#rbtUpdation").is(":checked")) {
         radioval = 2;
     }

     $.ajax({
         type: "POST",
         dataType: "json",
         contentType: "application/json;charset=utf-8",
         data: "{Radioval:'" + radioval + "',StartDate:'" + $("#startDate")[0].value + "',EndDate:'" + $("#endDate")[0].value + "'}",
         url: "StaffLeaveManagement.aspx/GetDataDateWise",
         success: function (msg) {
             deleteRow('tblApplied');
             if (msg.d.length > 0) {
                 addTableRow('#tblApplied', msg);
             }
             else {
                 jAlert('Record Not Found', 'Message', function (r) {
                 });
                 return;
             }
         },
         error: function (msg) {
             jAlert('Record Not Found', 'Error Message', function (r) {
             });
             return;
         }
     });
 }

 function displayFile() {
     debugger;

     var radioval = 0;
     if ($("#rbtAddition").is(":checked")) {
         radioval = 1;
     }
     else if ($("#rbtUpdation").is(":checked")) {
         radioval = 2;
     }

     $.ajax({
         type: "POST",
         dataType: "json",
         contentType: "application/json;charset=utf-8",
         data: "{Radioval:'" + radioval + "'}",
         url: "StaffLeaveManagement.aspx/ViewFile",
         success: function (msg) {
             window.open('../reports/ReportViewer.aspx?FileName=LeaveDetailsHOD.html&Form=HTML', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
         },
         error: function (msg) {
             jAlert('Record Not Found', 'Message', function (r) {
             });
             return;
         }
     });
 }


</script>

<%--===============================================================HTML=============================================================================--%>

 <input type="hidden" id="RequestID"/>
 <input type="hidden" id="StaffID"/>
 <input type="hidden" value="HR" class="pageHead" />
 
   <table style="width: 70%;" class="data-table" id="table1" align="center"
      border="0">
      <tr style="display:none;">
         <td colspan="4" align="center" >
            <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio" onclick='chechChange();'
               name="Chknewupdate" />
            PENDING &nbsp;&nbsp;&nbsp;
            <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate"  onclick='chechChange();'/>RECOMMENDED/CANCELLED
         </td>
      </tr>
      <tr>
      <td>Applied From</td>
      <td><input type='text' id='startDate' class="form-control input-sm" style="width: 100px;" /></td>
      <td>Applied Till</td>
      <td><input type='text' id='endDate' class="form-control input-sm" style="width: 100px;" /></td>
      </tr>
      <tr>
      <td colspan='4' align='center'>
      <input class="btn btn-github" id="btnSubmit" value="Submit" type="button" style="background-color:Green" onclick="getdetailsDateWise();" />
      <input class="button" id="btnclear" value="Refresh" type="button" onclick="location.reload();" />      
           <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
      </td>
      </tr>


   </table>
  

   <table style="width: 100%;" class="data-table" id="tblApplied" align="center"
      border="0">
     <tr style="color:Blue;">
      <td align="center">
      Sr. No
      </td>
          <td align="center">
      Applied On
      </td>
      <td align="center">
      Staff ID
      </td>
         
      <td>
      Staff Name
      </td>
      <td align="center">
      Leave Type
      </td>
     
      <td>
      Applied From
      </td>
      <td align="center">
      Leave Till
      </td>
      <td style="display:none;">
      Adjusted With
      </td>
      <td >
      Reason of Leave
      </td>
      <td align="center">
       Status
      </td>
      <td></td>
      </tr>
  </table>

  <table style="width: 100%;" class="data-table" id="tblAction" align="center"
      border="0">
      
      <tr>
      <td></td>
      <td>PL</td>
      <td style="width:0%">CL</td>
      <td style="display:none;">ML</td>
      <td>SL</td>
      <td>DL</td>
      <td>OL</td>
      <td>Total</td>
      </tr>

      <tr>
      <td>Alloted</td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="ELPL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="CL" disabled="disabled"/></td>
      <td style="display:none;"><input type="text" style="width: 100px;" class="form-control input-sm" id="MLSL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="SL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="DL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="OL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="TotalLeave" disabled="disabled"/></td>
      </tr>
      
      <tr>
      <td>Balance</td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="BalELPL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="BalCL" disabled="disabled"/></td>
      <td style="display:none;"><input type="text" style="width: 100px;" class="form-control input-sm" id="BalMLSL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="BalSL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="BalDL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="BalOL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="BalTotalLeave" disabled="disabled"/></td>
      </tr>
      
      <tr>
      <td></td>
      <td>Name</td>
      <td colspan='3' style='height:30px;' id='txtName'></td>
      <td>Leave Type</td>
      <td colspan='3' id='txtType'></td>
      </tr>
      
      
      <tr style="display:none;">
      <td></td>
      <td>Adjusting <br/> Faculty Name</td>
      <td colspan='3' style='height:30px;' id='txtAdjust'></td>
      <td>Status</td>
      <td colspan='3' id='txtadjuststatus'></td>
      </tr>

      <tr>
      <td></td>
      <td>Applied From</td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="AppliedFrom" disabled="disabled"/></td>
      <td>Applied Till</td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="AppliedTill" disabled="disabled"/></td>
      <td>Days</td>
      <td colspan='2'><label id='applieddays' style='color:Red;' /></td>
      </tr>
      
      <tr>
      <td></td>
      <td>Message</td>
      <td colspan='6'>
      <textarea rows='5' id='MssgStaff' style="width:550px;" disabled="disabled"></textarea>
      </td>
      </tr>

      <tr>
      <td></td>
      <td>Approve From</td>
      <td><input type="text" style="width: 150px;" class="form-control input-sm" id="ApproveFrom" /></td>
      <td>Approve Till</td>
      <td colspan='4'><input type="text" style="width: 150px;" class="form-control input-sm" id="ApproveTill" /></td>
      </tr>

      <tr>
      <td></td>
      <td>Message</td>
      <td colspan='6'>
      <textarea rows='5' id='MssgHOD' style="width:550px;" class="form-control" ></textarea>
      </td>
      <td colspan='2' style="display:none;">Status <br/> <label style='color:Blue;' id='lblHODStatus'></label> <br/><br/>
                     ON <br/> <label style='color:Blue;' id='lblHODTime'></label> 
      </td>
      </tr>

      <tr>
      <td colspan='8' align="center">
      <input class="btn btn-github" id="UpdateGrant" value="APPROVE" type="button" style="background-color:Green" onclick="EditUpdateData(this);" />
      <input class="btn btn-github" id="UpdateRevoke"  value="DECLINE" type="button"  style="background-color:RED" onclick="ConfirmRevokeLeave(this);" />
      </td>
      </tr>


      </table>

</asp:Content>



