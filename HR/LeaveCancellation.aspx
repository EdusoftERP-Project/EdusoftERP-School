<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="LeaveCancellation.aspx.cs" Inherits="HR_LeaveCancellation" %>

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
        getdetails();
        $('#tblAction').hide();

        $('#ApproveFrom')[0].value = fngetDate();
        $('#ApproveFrom').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });

        $('#ApproveTill')[0].value = fngetDate();
        $('#ApproveTill').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });

        $('#approvefromprinci')[0].value = fngetDate();
        $('#approvefromprinci').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });

        $('#approvetillprinci')[0].value = fngetDate();
        $('#approvetillprinci').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });

    });


    function chechChange() {
        debugger;
        getdetails();
    }

    function getdetails() {
        debugger;
        var radioval = 0;
        if ($("#rbtPending").is(":checked")) {
            radioval = 0;
        }
        else if ($("#rbtAddition").is(":checked")) {
            radioval = 1;
        }
        else if ($("#rbtUpdation").is(":checked")) {
            radioval = 2;
        }
        else if ($("#rbtAll").is(":checked")) {
            radioval = 3;
        }

        $.ajax({
            type: "POST",
            dataType: "json",
            contentType: "application/json;charset=utf-8",
            data: "{Radioval:'" + radioval + "'}",
            url: "LeaveCancellation.aspx/GetData",
            success: function (msg) {
                deleteRow('tblApplied');
                if (msg.d.length > 0) {
                    addTableRow('#tblApplied', msg);
                }
                else {
                    jAlert('Record Not Found', 'Error Message', function (r) {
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
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += msg.d[z].StudentCode;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:20%;'align='center' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:10%;'align='center' >";
                            tds += msg.d[z].MotherName;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:10%;'align='center' >";
                            tds += msg.d[z].FatherName;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:10%;'align='center' >";
                            tds += msg.d[z].Date;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:10%;'align='center' >";
                            tds += msg.d[z].Datenew;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:10%;'align='center' >";
                            tds += msg.d[z].CreatedDate;
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='width:10%;'align='center' >";
                            if (msg.d[z].FatherMail == "Canceled" || msg.d[z].FatherMail == "Applied" || msg.d[z].FatherMail == "Approved By HOD") {
                                // tds += "<input type='submit' value='Grant' id='Grant_" + msg.d[z].Applicant + "' class='btn btn-primary' onclick='UpdateData(this);'>";
                                tds += "<a href='#' onclick='UpdateData(this);' id='Grant_" + msg.d[z].Applicant + "' class='btn btn-primary'><b>EDIT</b></a>"
                            }
                            else {
                                //tds += "<input type='submit' value='Revoke' id='Revoke_" + msg.d[z].Applicant + "' class='btn btn-primary' onclick='UpdateData(this);'>";
                                tds += "<a href='#' onclick='UpdateData(this);' id='Revoke_" + msg.d[z].Applicant + "' class='btn btn-primary'><b>EDIT</b></a>"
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
            url: "LeaveCancellation.aspx/getAppliedData",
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

                $("#txtLeaveStatus").html(JSON.parse(msg.d)[0].LeaveStatus);
                if ((msg.d)[0].LeaveStatus == "Canceled") {
                    $("#txtLeaveStatus").css('color', 'red');
                }
                else if ((msg.d)[0].LeaveStatus == "Granted") {
                    $("#txtLeaveStatus").css('color', 'green');
                }

                $("#ApproveFrom").val(JSON.parse(msg.d)[0].ApprovedFrom);
                $("#ApproveTill").val(JSON.parse(msg.d)[0].ApprovedTill);

                $("#AppliedFrom").val(JSON.parse(msg.d)[0].RequestFrom);
                $("#AppliedTill").val(JSON.parse(msg.d)[0].RequestTill);
                $("#MssgHOD").val(JSON.parse(msg.d)[0].Reason);

                $("#approvefromprinci").val(JSON.parse(msg.d)[0].RequestFrom);
                $("#approvetillprinci").val(JSON.parse(msg.d)[0].RequestTill);


                $("#RequestID").val(JSON.parse(msg.d)[0].LeaveReqID);
                $("#StaffID").val(JSON.parse(msg.d)[0].StaffID);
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

        var from = $('#approvefromprinci').val().split("/");
        var f = new Date(from[2], from[1] - 1, from[0]);

        var till = $('#approvetillprinci').val().split("/");
        var t = new Date(till[2], till[1] - 1, till[0]);

        var tp = t - f;
        var diffDays = Math.ceil(tp / (1000 * 3600 * 24));
        diffDays = diffDays + 1;

        if ($('#MssgPrincipal').val() == "") {
            jAlert('Please Enter Your Message', 'Error Message', function (r) {
                return false;
            });
        }
        else if ($('#approvefromprinci').val() == "") {
            jAlert('Please Enter Cancel From Date', 'Error Message', function (r) {
                return false;
            });
        }
        else if ($('#approvetillprinci').val() == "") {
            jAlert('Please Enter Cancel Till Date', 'Error Message', function (r) {
                return false;
            });
        }
        else if (f>t) {
            jAlert('Please Check the date', 'Error Message', function (r) {
                return false;
            });
        }
        else {
            var type = control.id;
            $.ajax({
                type: "POST",
                dataType: "json",
                data: "{Type:'" + type + "',ApproveFrom:'" + $("#approvefromprinci").val() + "',ApproveTill:'" + $("#approvetillprinci").val() + "',Message:'" + $("#MssgPrincipal").val() + "',ReqID:'" + $("#RequestID").val() + "',ApproveDays:'" + diffDays + "'}",
                url: "LeaveCancellation.aspx/UpdateData",
                contentType: "application/json;charset=utf-8",
                success: function (msg) {

                    if (msg.d == "-10") {
                        jAlert('Error Occured.Contact Administrator', 'Error Message', function (r) {
                        });
                    }
                    else if (msg.d == "-100") {
                        jAlert('Error Occured.Please try Again', 'Error Message', function (r) {
                        });
                    }
                    else if (msg.d == "100") {
                        jAlert('Leave Canceled SuccessFully', 'Success Message', function (r) {
                            return false;
                        });
                    }
                    else if (msg.d == "200") {
                        jAlert('Leave Request has been Canceled', 'Success Message', function (r) {
                        });
                        return;
                    }
                    else if (msg.d == "-200") {
                        jAlert('Error Occured.Please try Again', 'Error Message', function (r) {
                        });
                    }
                    else {
                        jAlert('Error Occured.Please try again', 'Error Message', function (r) {
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Occured.Please try again', 'Error Message', function (r) {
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
            error: function (msg) {
            }
        });
    }

</script>

<%--===============================================================HTML=============================================================================--%>

 <input type="hidden" id="RequestID"/>
 <input type="hidden" id="StaffID"/>
 <input type="hidden" value="HR" class="pageHead" />
   <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Leave Cancellation</span>--%>
   <table style="width: 70%;" class="data-table" id="table1" align="center"
      border="0">
      <tr>
         <td colspan="4" align="center" >
         
            <input type="radio" value="0" id="rbtPending" checked="checked" class="inputRadio" onclick='chechChange();'
               name="Chknewupdate" />
            PENDING &nbsp;&nbsp;&nbsp;
            <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate"  onclick='chechChange();'/> CANCELLED
            &nbsp;&nbsp;&nbsp;
            <input type="radio" value="3" id="rbtAll" class="inputRadio" name="Chknewupdate"  onclick='chechChange();'/> All
        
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
      <td>
      Staff Name
      </td>
      <td>
      Leave Type
      </td>
      <td>
      Leave Status
      </td>
      <td>
      Leave Approved From
      </td>
      <td>
      Leave Approved Till
      </td>
      <td>
      Cancellation Applied On
      </td>
      <td>
      </td>
      </tr>
  </table>

  <table style="width: 100%;" class="data-table" id="tblAction" align="center"
      border="0">
      
      <tr>
      <td></td>
      <td>EL</td>
      <td>CL</td>
      <td>ML</td>
      <td>SL</td>
      <td>DL</td>
      <td>OL</td>
      <td>Total</td>
      </tr>

      <tr>
      <td>Alloted</td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="ELPL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="CL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="MLSL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="SL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="DL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="OL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="TotalLeave" disabled="disabled"/></td>
      </tr>
      
      <tr>
      <td>Balance</td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="BalELPL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="BalCL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="BalMLSL" disabled="disabled"/></td>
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
      <td id='txtType'></td>
      <td id='txtLeaveStatus'></td>
      </tr>
      
      <tr id='approvedprevious'>
      <td></td>
      <td id="approvedfrompreivious">Approved From</td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="ApproveFrom" disabled="disabled"/></td>
      <td id="approvedtillpreivious">Approved Till</td>
      <td colspan='4'><input type="text" style="width: 150px;" class="form-control input-sm" id="ApproveTill" disabled="disabled"/></td>
      </tr>
      
      <tr>
      <td></td>
      <td>Cancellation <br/> Applied From</td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="AppliedFrom" disabled="disabled"/></td>
      <td>Cancellation <br/> Applied From</td>
      <td colspan='4'><input type="text" style="width: 100px;" class="form-control input-sm" id="AppliedTill" disabled="disabled"/></td>
      </tr>

      <tr>
      <td></td>
      <td>Reson</td>
      <td colspan='6'>
      <textarea rows='5' id='MssgHOD' style="width:550px;" disabled="disabled"></textarea>
      </td>
      </tr>

      <tr>
      <td></td>
      <td>Cancel From</td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="approvefromprinci"  /></td>
      <td>Cancel Till</td>
      <td colspan='4'><input type="text" style="width: 100px;" class="form-control input-sm" id="approvetillprinci" /></td>
      </tr>

      <tr>
      <td></td>
      <td>Message</td>
      <td colspan='6'>
      <textarea rows='5' id='MssgPrincipal' style="width:550px;" ></textarea>
      </td>
      </tr>


      <tr>
      <td colspan='8' align="center">
      <input class="btn btn-github" id="UpdateGrant" value="Approve" type="button" style="background-color:Green" onclick="EditUpdateData(this);" />
      <input class="btn btn-github" id="UpdateRevoke"  value="Reject" type="button"  style="background-color:RED" onclick="ConfirmRevokeLeave(this);" />
      </td>
      </tr>


      </table>

</asp:Content>







